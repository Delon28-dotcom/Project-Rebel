using System.Collections;
using UnityEngine;

// --- STATE MACHINE BASE UNTUK KNIGHT ---
public abstract class KnightState
{
    protected EnemyKnightAI knight;
    protected Rigidbody2D rb;
    protected Animator anim;

    public KnightState(EnemyKnightAI knight)
    {
        this.knight = knight;
        this.rb = knight.RB;
        this.anim = knight.Anim;
    }

    public virtual void Enter() { }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
    public virtual void Exit() { }
}

public class EnemyKnightAI : MonoBehaviour
{
    public Rigidbody2D RB { get; private set; }
    public Animator Anim { get; private set; }
    public Transform PlayerTransform { get; private set; }

    [Header("Movement Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float chaseRange = 8f;
    public float attackRange = 1.8f;

    [Header("Combat Settings")]
    public int attackDamage = 15;
    public float attackCooldown = 1.5f;
    [Range(0f, 1f)] public float blockChance = 0.4f; // 40% peluang block saat diserang
    public float blockDuration = 0.8f;
    public LayerMask groundLayer;
    public LayerMask targetLayer;

    [Header("Persistence")]
    public string enemyID;

    // FSM Controller
    public KnightState currentState { get; private set; }
    public string currentStateNameDebug; // Untuk melihat State aktif di Inspector

    private Health health;
    private bool isDead = false;
    public int FacingDirection { get; private set; } = 1; // Default Kanan (1), Kiri (-1)

    private void Awake()
    {
        RB = GetComponent<Rigidbody2D>();
        Anim = GetComponentInChildren<Animator>();
        
        health = GetComponent<Health>();
        if (health == null)
        {
            health = GetComponentInChildren<Health>();
        }
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnDamaged += HandleDamage;
            health.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDamaged -= HandleDamage;
            health.OnDeath -= HandleDeath;
        }
    }

    private void Start()
    {
        // Temukan player secara otomatis
        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            PlayerTransform = player.transform;
            if (targetLayer == 0)
            {
                targetLayer = 1 << player.gameObject.layer;
            }
        }

        // Pengecekan status mati permanen dari manager
        WorldStateManager stateManager = ServiceLocator.Get<WorldStateManager>(false);
        if (stateManager != null && !string.IsNullOrEmpty(enemyID) && stateManager.HasState(enemyID))
        {
            Destroy(gameObject);
            return;
        }

        // Set default ground layer ke "Ground" jika belum diset
        if (groundLayer == 0)
        {
            groundLayer = LayerMask.GetMask("Ground");
        }

        // Mulai FSM di status Patroli
        ChangeState(new KnightPatrolState(this));
    }

    private void Update()
    {
        if (isDead) return;

        if (PlayerTransform == null)
        {
            Player player = FindFirstObjectByType<Player>();
            if (player != null) PlayerTransform = player.transform;
            return;
        }

        currentState?.LogicUpdate();
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        currentState?.PhysicsUpdate();
    }

    public void ChangeState(KnightState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentStateNameDebug = newState.GetType().Name;
        currentState?.Enter();
    }

    private void HandleDamage(Vector2 sourcePosition)
    {
        if (isDead) return;

        // Cek jika sedang dalam state block/death/damage
        if (currentState is KnightBlockState || currentState is KnightDeathState) return;

        // Mekanik Peluang Tangkisan Shield Block!
        if (Random.value < blockChance)
        {
            ChangeState(new KnightBlockState(this));
        }
        else
        {
            ChangeState(new KnightStaggeredState(this));
        }
    }

    private void HandleDeath(Vector2 sourcePosition)
    {
        if (isDead) return;
        isDead = true;
        ChangeState(new KnightDeathState(this));
    }

    public void Flip()
    {
        FacingDirection *= -1;
        Vector3 scale = transform.localScale;
        
        // Base sprite Hero Knight menghadap KANAN (Scale X positif = Kanan, Scale X negatif = Kiri)
        scale.x = Mathf.Abs(scale.x) * FacingDirection;
        transform.localScale = scale;
    }

    public void FaceTarget(Transform target)
    {
        float offset = target.position.x - transform.position.x;
        if (Mathf.Abs(offset) < 0.2f) return;

        int targetDirection = offset > 0 ? 1 : -1;
        if (targetDirection != FacingDirection)
        {
            Flip();
        }
    }

    // Fungsi kosong untuk menangkap Animation Event bawaan dari aset agar tidak error
    public void Attack()
    {
        // Sengaja dibiarkan kosong karena serangan ditangani lewat Coroutine di State
    }

    public void AttackAnimationFinished()
    {
        // Sama, fungsi kosong untuk menghindari error "has no receiver"
    }

    public void DealDamage(int damageAmount, float range)
    {
        Vector2 checkPos = (Vector2)transform.position + new Vector2(FacingDirection * 1.0f, 0f);
        Collider2D hit = Physics2D.OverlapCircle(checkPos, range, targetLayer);
        if (hit != null)
        {
            Health playerHealth = hit.GetComponentInChildren<Health>();
            if (playerHealth == null) playerHealth = hit.GetComponent<Health>();

            if (playerHealth != null)
            {
                playerHealth.ChangeHealth(-damageAmount, transform.position);
                Debug.Log($"[Knight AI] Hit Player! Deals {-damageAmount} damage.");
            }
        }
    }

    // Fungsi visualisasi area serang di Editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 checkPos = transform.position + new Vector3(FacingDirection * 1.0f, 0f, 0f);
        Gizmos.DrawWireSphere(checkPos, attackRange * 0.7f);
    }
}

// ==================== KNIGHT FSM STATES IMPLEMENTATIONS ====================

// 1. STATE PATROL (PATROLI BOLAK-BALIK)
public class KnightPatrolState : KnightState
{
    private float idleTimer;
    private bool isIdle;

    public KnightPatrolState(EnemyKnightAI knight) : base(knight) { }

    public override void Enter()
    {
        isIdle = false;
        anim.Play("Run");
    }

    public override void LogicUpdate()
    {
        if (knight.PlayerTransform == null) return;

        // Deteksi player
        float distance = Vector2.Distance(knight.transform.position, knight.PlayerTransform.position);
        if (distance <= knight.chaseRange)
        {
            knight.ChangeState(new KnightChaseState(knight));
            return;
        }

        if (isIdle)
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                isIdle = false;
                knight.Flip();
                anim.Play("Run");
            }
        }
        else
        {
            // Deteksi Dinding menggunakan Raycast
            Vector2 origin = knight.transform.position;
            RaycastHit2D wallHit = Physics2D.Raycast(origin, new Vector2(knight.FacingDirection, 0f), 0.8f, knight.groundLayer);
            
            // Deteksi Jurang/Cliff di depan bawah
            Vector2 cliffOrigin = new Vector2(knight.transform.position.x + (knight.FacingDirection * 0.5f), knight.transform.position.y);
            RaycastHit2D cliffHit = Physics2D.Raycast(cliffOrigin, Vector2.down, 1.5f, knight.groundLayer);

            // Jika menabrak dinding atau mendeteksi jurang
            if (wallHit.collider != null || cliffHit.collider == null)
            {
                isIdle = true;
                idleTimer = Random.Range(1f, 2.5f);
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                anim.Play("Idle");
            }
        }
    }

    public override void PhysicsUpdate()
    {
        if (isIdle) return;
        rb.linearVelocity = new Vector2(knight.FacingDirection * knight.patrolSpeed, rb.linearVelocity.y);
    }
}

// 2. STATE CHASE (MENGEJAR PLAYER)
public class KnightChaseState : KnightState
{
    public KnightChaseState(EnemyKnightAI knight) : base(knight) { }

    public override void Enter()
    {
        anim.Play("Run");
    }

    public override void LogicUpdate()
    {
        if (knight.PlayerTransform == null) return;

        float distance = Vector2.Distance(knight.transform.position, knight.PlayerTransform.position);
        
        // Player kabur terlalu jauh
        if (distance > knight.chaseRange * 1.5f)
        {
            knight.ChangeState(new KnightPatrolState(knight));
            return;
        }

        knight.FaceTarget(knight.PlayerTransform);

        // Jika dekat player, serang!
        if (distance <= knight.attackRange)
        {
            knight.ChangeState(new KnightAttackState(knight));
        }
    }

    public override void PhysicsUpdate()
    {
        if (knight.PlayerTransform == null) return;
        rb.linearVelocity = new Vector2(knight.FacingDirection * knight.chaseSpeed, rb.linearVelocity.y);
    }
}

// 3. STATE ATTACK (COMBO SLASH)
public class KnightAttackState : KnightState
{
    private Coroutine attackCoroutine;

    public KnightAttackState(EnemyKnightAI knight) : base(knight) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        attackCoroutine = knight.StartCoroutine(ExecuteAttack());
    }

    private IEnumerator ExecuteAttack()
    {
        float rand = Random.value;
        string attackName = "Attack1";
        if (rand > 0.66f) attackName = "Attack3";
        else if (rand > 0.33f) attackName = "Attack2";

        anim.Play(attackName);
        Debug.Log($"[Knight FSM] Melancarkan {attackName}");

        yield return new WaitForSeconds(0.35f);
        
        // Berikan damage
        knight.DealDamage(knight.attackDamage, knight.attackRange * 0.9f);
        
        yield return new WaitForSeconds(0.35f);

        // Cooldown sebelum bisa jalan/mengejar lagi
        knight.ChangeState(new KnightCooldownState(knight));
    }

    public override void Exit()
    {
        if (attackCoroutine != null)
        {
            knight.StopCoroutine(attackCoroutine);
        }
        rb.linearVelocity = Vector2.zero;
    }
}

// 4. STATE COOLDOWN
public class KnightCooldownState : KnightState
{
    private float timer;

    public KnightCooldownState(EnemyKnightAI knight) : base(knight) { }

    public override void Enter()
    {
        anim.Play("Idle");
        rb.linearVelocity = Vector2.zero;
        timer = knight.attackCooldown;
    }

    public override void LogicUpdate()
    {
        if (knight.PlayerTransform == null) return;

        knight.FaceTarget(knight.PlayerTransform);
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            knight.ChangeState(new KnightChaseState(knight));
        }
    }
}

// 5. STATE BLOCK (SHIELD BLOCK INVULNERABLE)
public class KnightBlockState : KnightState
{
    private float timer;
    private Health health;

    public KnightBlockState(EnemyKnightAI knight) : base(knight)
    {
        health = knight.GetComponent<Health>();
        if (health == null) health = knight.GetComponentInChildren<Health>();
    }

    public override void Enter()
    {
        timer = knight.blockDuration;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Block");
        Debug.Log("<color=blue>[Knight FSM] SHIELD BLOCK! Menangkis serangan.</color>");

        if (health != null)
        {
            health.isInvulnerable = true;
        }
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            knight.ChangeState(new KnightChaseState(knight));
        }
    }

    public override void Exit()
    {
        if (health != null)
        {
            health.isInvulnerable = false;
        }

        // Setelah berhasil menangkis, langsung lancarkan serangan balasan instan!
        if (knight.PlayerTransform != null)
        {
            float distance = Vector2.Distance(knight.transform.position, knight.PlayerTransform.position);
            if (distance <= knight.attackRange * 1.2f)
            {
                // Counter attack!
                knight.ChangeState(new KnightAttackState(knight));
            }
        }
    }
}

// 6. STATE STAGGERED (LUMPUH KARENA HIT)
public class KnightStaggeredState : KnightState
{
    private float timer;

    public KnightStaggeredState(EnemyKnightAI knight) : base(knight) { }

    public override void Enter()
    {
        timer = 0.5f;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Take Hit");
        
        // Efek kedip merah terluka
        SpriteRenderer sr = knight.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.red;
        }
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            knight.ChangeState(new KnightChaseState(knight));
        }
    }

    public override void Exit()
    {
        SpriteRenderer sr = knight.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.white;
        }
    }
}

// 7. STATE DEATH (MATI PERMANEN)
public class KnightDeathState : KnightState
{
    public KnightDeathState(EnemyKnightAI knight) : base(knight) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        
        Collider2D col = knight.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        anim.Play("Death");
        Debug.Log("<color=red>[Knight FSM] Knight defeated!</color>");

        // Simpan status mati agar tidak respawn saat ganti scene
        WorldStateManager stateManager = ServiceLocator.Get<WorldStateManager>(false);
        if (stateManager != null && !string.IsNullOrEmpty(knight.enemyID))
        {
            stateManager.SaveState(knight.enemyID);
        }
    }
}
