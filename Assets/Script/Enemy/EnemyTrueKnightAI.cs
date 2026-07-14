using System.Collections;
using UnityEngine;

// --- STATE MACHINE BASE UNTUK TRUE KNIGHT ---
public abstract class TrueKnightState
{
    protected EnemyTrueKnightAI boss;
    protected Rigidbody2D rb;
    protected Animator anim;

    public TrueKnightState(EnemyTrueKnightAI boss)
    {
        this.boss = boss;
        this.rb = boss.RB;
        this.anim = boss.Anim;
    }

    public virtual void Enter() { }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
    public virtual void Exit() { }
}

public class EnemyTrueKnightAI : MonoBehaviour
{
    public Rigidbody2D RB { get; private set; }
    public Animator Anim { get; private set; }
    public Transform PlayerTransform { get; private set; }

    [Header("Movement Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 3.5f;
    public float chaseRange = 9f;
    public float attackRange = 2.2f; // Diubah dari 1.8f ke 2.2f agar jangkauan serang pedang pas dengan visualnya

    [Header("Combat Settings")]
    public int attackDamage = 18;
    public float attackCooldown = 1.5f;
    [Range(0f, 1f)] public float blockChance = 0.4f; // 40% peluang block di Fase 1
    public float blockDuration = 0.8f;
    public LayerMask groundLayer;
    public LayerMask targetLayer;

    [Header("Persistence")]
    public string enemyID;

    // FSM Controller
    public TrueKnightState currentState { get; private set; }
    public string currentStateNameDebug; // Untuk melihat State aktif di Inspector

    private Health health;
    private bool isDead = false;
    public bool isPhase2 { get; private set; } = false;
    public int FacingDirection { get; private set; } = -1; // Default Kiri (-1) seperti Bringer dan Wizard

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
        // Set scale awal sesuai FacingDirection (Default -1 = LEFT)
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * FacingDirection;
        transform.localScale = scale;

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

        // PENGAMAN MUTLAK: Paksa attackRange minimal 2.2f agar jangkauan pedang selalu aman
        if (attackRange < 2.2f)
        {
            attackRange = 2.2f;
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
        ChangeState(new TrueKnightPatrolState(this));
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

        // Cek transisi Fase 2 (HP < 50%)
        CheckPhaseTransition();

        currentState?.LogicUpdate();
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        currentState?.PhysicsUpdate();
    }

    private void CheckPhaseTransition()
    {
        if (isPhase2 || health == null) return;

        float hpPercent = (float)health.health / health.maxHealth;
        if (hpPercent <= 0.5f)
        {
            isPhase2 = true;
            chaseSpeed *= 1.3f; // Lebih cepat di Fase 2
            blockChance = Mathf.Min(blockChance * 1.5f, 0.8f); // Lebih defensif/agresif (max 80% block chance)
            Debug.Log("<color=orange>[True Knight FSM] PHASE 2 ACTIVATED! RAGE MODE!</color>");
        }
    }

    public void ChangeState(TrueKnightState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentStateNameDebug = newState.GetType().Name;
        currentState?.Enter();
    }

    private void HandleDamage(Vector2 sourcePosition)
    {
        if (isDead) return;

        // Cek jika sedang dalam state block/death
        if (currentState is TrueKnightBlockState || currentState is TrueKnightDeathState) return;

        // Mekanik Peluang Tangkisan Shield Block
        if (Random.value < blockChance)
        {
            ChangeState(new TrueKnightBlockState(this));
        }
        else
        {
            ChangeState(new TrueKnightStaggeredState(this));
        }
    }

    private void HandleDeath(Vector2 sourcePosition)
    {
        if (isDead) return;
        isDead = true;
        ChangeState(new TrueKnightDeathState(this));
    }

    public void Flip()
    {
        FacingDirection *= -1;
        Vector3 scale = transform.localScale;
        
        // Base sprite True Knight menghadap KANAN (Scale X positif = Kanan, Scale X negatif = Kiri)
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
                Debug.Log($"[True Knight AI] Hit Player! Deals {-damageAmount} damage.");
            }
        }
    }

    // Fungsi visualisasi area serang di Editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 checkPos = transform.position + new Vector3(FacingDirection * 1.0f, 0f, 0f);
        Gizmos.DrawWireSphere(checkPos, attackRange * 0.9f);
    }
}

// ==================== TRUE KNIGHT FSM STATES IMPLEMENTATIONS ====================

// 1. STATE PATROL (PATROLI BOLAK-BALIK DENGAN RAYCAST)
public class TrueKnightPatrolState : TrueKnightState
{
    private float idleTimer;
    private bool isIdle;

    public TrueKnightPatrolState(EnemyTrueKnightAI boss) : base(boss) { }

    public override void Enter()
    {
        isIdle = false;
        anim.Play("Run");
    }

    public override void LogicUpdate()
    {
        if (boss.PlayerTransform == null) return;

        float xDistance = Mathf.Abs(boss.PlayerTransform.position.x - boss.transform.position.x);
        float yDistance = Mathf.Abs(boss.PlayerTransform.position.y - boss.transform.position.y);

        // Deteksi player (Gunakan pemisah horizontal & vertikal agar lebih stabil)
        if (xDistance <= boss.chaseRange && yDistance <= 4f)
        {
            boss.ChangeState(new TrueKnightChaseState(boss));
            return;
        }

        if (isIdle)
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                isIdle = false;
                boss.Flip();
                anim.Play("Run");
            }
        }
        else
        {
            // Deteksi Dinding menggunakan Raycast
            Vector2 origin = boss.transform.position;
            RaycastHit2D wallHit = Physics2D.Raycast(origin, new Vector2(boss.FacingDirection, 0f), 0.8f, boss.groundLayer);
            
            // Deteksi Jurang/Cliff di depan bawah
            Vector2 cliffOrigin = new Vector2(boss.transform.position.x + (boss.FacingDirection * 0.5f), boss.transform.position.y);
            RaycastHit2D cliffHit = Physics2D.Raycast(cliffOrigin, Vector2.down, 1.5f, boss.groundLayer);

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
        rb.linearVelocity = new Vector2(boss.FacingDirection * boss.patrolSpeed, rb.linearVelocity.y);
    }
}

// 2. STATE CHASE (MENGEJAR PLAYER - MENGGUNAKAN LOGIKA THE KING)
public class TrueKnightChaseState : TrueKnightState
{
    public TrueKnightChaseState(EnemyTrueKnightAI boss) : base(boss) { }

    public override void Enter()
    {
        anim.Play("Run");
    }

    public override void LogicUpdate()
    {
        if (boss.PlayerTransform == null) return;

        float xDistance = Mathf.Abs(boss.PlayerTransform.position.x - boss.transform.position.x);
        float yDistance = Mathf.Abs(boss.PlayerTransform.position.y - boss.transform.position.y);
        
        // Player kabur terlalu jauh secara horizontal atau vertikal
        if (xDistance > boss.chaseRange * 1.5f || yDistance > boss.chaseRange * 1.5f)
        {
            boss.ChangeState(new TrueKnightPatrolState(boss));
            return;
        }

        boss.FaceTarget(boss.PlayerTransform);

        // Jika masuk jarak serang horizontal & sejajar secara vertikal (Persis seperti The King)
        if (xDistance <= boss.attackRange && yDistance <= 2.5f)
        {
            boss.ChangeState(new TrueKnightAttackState(boss));
        }
    }

    public override void PhysicsUpdate()
    {
        if (boss.PlayerTransform == null) return;

        float xDistance = Mathf.Abs(boss.PlayerTransform.position.x - boss.transform.position.x);
        if (xDistance <= boss.attackRange)
        {
            // Hentikan kecepatan sumbu X agar tidak terus berlari nempel ke tubuh player!
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        else
        {
            // Jalan menuju player
            float moveDir = boss.PlayerTransform.position.x > boss.transform.position.x ? 1f : -1f;
            rb.linearVelocity = new Vector2(moveDir * boss.chaseSpeed, rb.linearVelocity.y);
        }
    }
}

// 3. STATE ATTACK (COMBO SLASH DENGAN OVERHEAD SLAM DI FASE 2)
public class TrueKnightAttackState : TrueKnightState
{
    private Coroutine attackCoroutine;

    public TrueKnightAttackState(EnemyTrueKnightAI boss) : base(boss) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        attackCoroutine = boss.StartCoroutine(ExecuteAttack());
    }

    private IEnumerator ExecuteAttack()
    {
        float rand = Random.value;
        string attackName = "Attack1";

        if (boss.isPhase2)
        {
            // Di Fase 2, boss bisa menggunakan Attack 3 (Heavy Slam) dengan peluang tinggi
            if (rand > 0.6f)
            {
                attackName = "Attack3";
            }
            else if (rand > 0.3f)
            {
                attackName = "Attack2";
            }
        }
        else
        {
            if (rand > 0.5f)
            {
                attackName = "Attack2";
            }
        }

        anim.Play(attackName);
        Debug.Log($"[True Knight FSM] Melancarkan {attackName}");

        if (attackName == "Attack3")
        {
            // Serangan melompat (Slam) ke depan
            rb.linearVelocity = new Vector2(boss.FacingDirection * 4f, 5f);
            yield return new WaitForSeconds(0.45f);
            rb.linearVelocity = Vector2.zero;
            boss.DealDamage(Mathf.RoundToInt(boss.attackDamage * 1.5f), boss.attackRange * 1.2f); // 1.5x damage untuk heavy slam
            yield return new WaitForSeconds(0.45f);
        }
        else
        {
            yield return new WaitForSeconds(0.35f);
            boss.DealDamage(boss.attackDamage, boss.attackRange * 1.0f);
            yield return new WaitForSeconds(0.35f);
        }

        boss.ChangeState(new TrueKnightCooldownState(boss));
    }

    public override void Exit()
    {
        if (attackCoroutine != null)
        {
            boss.StopCoroutine(attackCoroutine);
        }
        rb.linearVelocity = Vector2.zero;
    }
}

// 4. STATE COOLDOWN
public class TrueKnightCooldownState : TrueKnightState
{
    private float timer;

    public TrueKnightCooldownState(EnemyTrueKnightAI boss) : base(boss) { }

    public override void Enter()
    {
        anim.Play("Idle");
        rb.linearVelocity = Vector2.zero;
        // Jeda serangan lebih cepat di Fase 2
        timer = boss.isPhase2 ? boss.attackCooldown * 0.7f : boss.attackCooldown;
    }

    public override void LogicUpdate()
    {
        if (boss.PlayerTransform == null) return;

        boss.FaceTarget(boss.PlayerTransform);
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            boss.ChangeState(new TrueKnightChaseState(boss));
        }
    }
}

// 5. STATE BLOCK (SHIELD BLOCK)
public class TrueKnightBlockState : TrueKnightState
{
    private float timer;
    private Health health;

    public TrueKnightBlockState(EnemyTrueKnightAI boss) : base(boss)
    {
        health = boss.GetComponent<Health>();
        if (health == null) health = boss.GetComponentInChildren<Health>();
    }

    public override void Enter()
    {
        timer = boss.blockDuration;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Block");
        Debug.Log("<color=blue>[True Knight FSM] SHIELD BLOCK! Menangkis serangan.</color>");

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
            // Setelah memblokir, langsung lakukan serangan balasan jika dekat
            if (boss.PlayerTransform != null)
            {
                float distance = Vector2.Distance(boss.transform.position, boss.PlayerTransform.position);
                if (distance <= boss.attackRange * 1.3f)
                {
                    boss.ChangeState(new TrueKnightAttackState(boss));
                    return;
                }
            }

            // Jika jauh, kembali mengejar
            boss.ChangeState(new TrueKnightChaseState(boss));
        }
    }

    public override void Exit()
    {
        if (health != null)
        {
            health.isInvulnerable = false;
        }
    }
}

// 6. STATE STAGGERED (LUMPUH KARENA HIT)
public class TrueKnightStaggeredState : TrueKnightState
{
    private float timer;

    public TrueKnightStaggeredState(EnemyTrueKnightAI boss) : base(boss) { }

    public override void Enter()
    {
        timer = 0.4f;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Take Hit");
        
        // Efek kedip merah
        SpriteRenderer sr = boss.GetComponentInChildren<SpriteRenderer>();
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
            boss.ChangeState(new TrueKnightChaseState(boss));
        }
    }

    public override void Exit()
    {
        SpriteRenderer sr = boss.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.white;
        }
    }
}

// 7. STATE DEATH (MATI PERMANEN)
public class TrueKnightDeathState : TrueKnightState
{
    public TrueKnightDeathState(EnemyTrueKnightAI boss) : base(boss) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f; // Matikan gravitasi agar mayat tidak jatuh menembus tanah!
        
        Collider2D col = boss.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Geser posisi Y ke bawah sedikit saat mati agar mayat center-pivot tidak melayang di udara
        boss.transform.position = new Vector3(boss.transform.position.x, boss.transform.position.y - 0.9f, boss.transform.position.z);

        anim.Play("Death");
        Debug.Log("<color=red>[True Knight FSM] True Knight defeated!</color>");

        // Simpan status mati
        WorldStateManager stateManager = ServiceLocator.Get<WorldStateManager>(false);
        if (stateManager != null && !string.IsNullOrEmpty(boss.enemyID))
        {
            stateManager.SaveState(boss.enemyID);
        }
    }
}
