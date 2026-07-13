using System.Collections;
using UnityEngine;

// --- STATE MACHINE BASE ---
public abstract class KingState
{
    protected EnemyKingAI boss;
    protected Rigidbody2D rb;
    protected Animator anim;

    public KingState(EnemyKingAI boss)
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

public class EnemyKingAI : MonoBehaviour
{
    // Properti FSM
    public Rigidbody2D RB { get; private set; }
    public Animator Anim { get; private set; }
    public Transform PlayerTransform { get; private set; }

    [Header("Settings")]
    public float walkSpeed = 2f;
    public float runSpeed = 4.5f;
    public float chaseRange = 12f;
    public float attackRange = 3.2f;

    [Header("Combat")]
    public int attack1Damage = 15;
    public int attack2Damage = 25;
    public int attack3Damage = 35;
    public float attackCooldown = 2f;
    public LayerMask targetLayer;
    public Transform attackPoint;

    [Header("Poise Settings")]
    public float maxPoise = 100f;
    public float staggerDuration = 0.8f;
    public float currentPoise { get; set; }

    [Header("Phase 2")]
    public float phase2HealthPercent = 0.5f;
    public bool isPhase2 { get; private set; } = false;

    // FSM Controller
    public KingState currentState { get; private set; }
    public string currentStateNameDebug; // Untuk memantau State aktif di Inspector

    private Health health;
    private bool isDead = false;

    private void Awake()
    {
        RB = GetComponent<Rigidbody2D>();
        Anim = GetComponentInChildren<Animator>();
        
        health = GetComponent<Health>();
        if (health == null)
        {
            health = GetComponentInChildren<Health>();
        }

        currentPoise = maxPoise;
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
        // Temukan player secara dinamis
        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            PlayerTransform = player.transform;
            if (targetLayer == 0)
            {
                targetLayer = 1 << player.gameObject.layer;
            }
        }

        if (attackPoint == null)
        {
            attackPoint = transform;
        }

        // Mulai FSM dengan State Idle
        ChangeState(new KingIdleState(this));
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

        CheckPhaseTransition();

        // Jalankan logika FSM per-frame
        currentState?.LogicUpdate();
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        currentState?.PhysicsUpdate();
    }

    public void ChangeState(KingState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentStateNameDebug = newState.GetType().Name;
        currentState?.Enter();
    }

    private void CheckPhaseTransition()
    {
        if (isPhase2 || health == null) return;

        float hpPercent = (float)health.health / health.maxHealth;
        if (hpPercent <= phase2HealthPercent)
        {
            isPhase2 = true;
            ChangeState(new KingPhase2IntroState(this));
        }
    }

    private void HandleDamage(Vector2 sourcePosition)
    {
        if (isDead) return;

        currentPoise -= 20f;

        // Hanya terkejut/staggered jika poise pecah
        if (currentPoise <= 0 && 
            currentState is not KingAttackState && 
            currentState is not KingIntroState && 
            currentState is not KingPhase2IntroState &&
            currentState is not KingDeathState)
        {
            ChangeState(new KingStaggeredState(this));
        }
    }

    private void HandleDeath(Vector2 sourcePosition)
    {
        if (isDead) return;
        isDead = true;
        ChangeState(new KingDeathState(this));
    }

    public void FaceTarget(Transform target)
    {
        float offset = target.position.x - transform.position.x;
        if (Mathf.Abs(offset) < 0.3f) return;

        int targetDirection = offset > 0 ? 1 : -1;
        
        // Aset sprite The King menghadap KANAN secara bawaan (scale.x positif = kanan / 1, scale.x negatif = kiri / -1)
        int currentFacing = transform.localScale.x > 0 ? 1 : -1;

        if (targetDirection != currentFacing)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * targetDirection;
            transform.localScale = scale;
        }
    }

    public void DealDamageInArea(int damageAmount, float range)
    {
        Transform checkPoint = attackPoint != null ? attackPoint : transform;
        Collider2D hit = Physics2D.OverlapCircle(checkPoint.position, range, targetLayer);
        if (hit != null)
        {
            Health playerHealth = hit.GetComponentInChildren<Health>();
            if (playerHealth == null) playerHealth = hit.GetComponent<Health>();

            if (playerHealth != null)
            {
                playerHealth.ChangeHealth(-damageAmount, transform.position);
                Debug.Log($"THE KING: Hit Player! Deals {-damageAmount} damage.");
            }
        }
    }
}

// ==================== FSM STATES IMPLEMENTATIONS ====================

// 1. STATE IDLE
public class KingIdleState : KingState
{
    public KingIdleState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        anim.Play("Idle");
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    public override void LogicUpdate()
    {
        if (boss.PlayerTransform == null) return;

        float distance = Vector2.Distance(boss.transform.position, boss.PlayerTransform.position);
        if (distance <= boss.chaseRange)
        {
            boss.ChangeState(new KingIntroState(boss));
        }
    }
}

// 2. STATE INTRO (BATTLE ROAR)
public class KingIntroState : KingState
{
    private float timer;

    public KingIntroState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        timer = 1.2f;
        rb.linearVelocity = Vector2.zero;
        boss.FaceTarget(boss.PlayerTransform);
        anim.Play("Attack3"); // Memutar animasi raungan menggunakan Attack3
        Debug.Log("<color=red>THE KING: Battle Initiated! Roaaaaar!</color>");
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            boss.ChangeState(new KingChaseState(boss));
        }
    }
}

// 3. STATE CHASE (MENGEJAR PLAYER)
public class KingChaseState : KingState
{
    public KingChaseState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        anim.Play("Run");
    }

    public override void LogicUpdate()
    {
        if (boss.PlayerTransform == null) return;

        float xDistance = Mathf.Abs(boss.PlayerTransform.position.x - boss.transform.position.x);
        float yDistance = Mathf.Abs(boss.PlayerTransform.position.y - boss.transform.position.y);

        // Jika player kabur terlalu jauh, kembali bersiap di singgasana
        if (xDistance > boss.chaseRange * 1.6f || yDistance > boss.chaseRange)
        {
            boss.ChangeState(new KingIdleState(boss));
            return;
        }

        boss.FaceTarget(boss.PlayerTransform);

        // Cetak log diagnostik saat player mendekati boss
        if (xDistance < boss.attackRange * 1.5f)
        {
            Debug.Log($"[King FSM] Player mendekat! Jarak X: {xDistance:F2} (Target <= {boss.attackRange:F2}), Jarak Y: {yDistance:F2} (Target <= 3.5)");
        }

        // Jika masuk jarak serang horizontal & sejajar secara vertikal (Toleransi Y ditingkatkan ke 3.5f)
        if (xDistance <= boss.attackRange && yDistance <= 3.5f)
        {
            Debug.Log($"[King FSM] Syarat terpenuhi! Mengubah state ke KingAttackState.");
            boss.ChangeState(new KingAttackState(boss));
        }
    }

    public override void PhysicsUpdate()
    {
        if (boss.PlayerTransform == null) return;

        // Berjalan/berlari menuju player
        float speed = boss.isPhase2 ? boss.runSpeed : boss.walkSpeed;
        float moveDir = boss.PlayerTransform.position.x > boss.transform.position.x ? 1f : -1f;
        rb.linearVelocity = new Vector2(moveDir * speed, rb.linearVelocity.y);
    }
}

// 4. STATE ATTACK (MELANCARKAN SERANGAN ACAK)
public class KingAttackState : KingState
{
    private Coroutine attackCoroutine;

    public KingAttackState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        attackCoroutine = boss.StartCoroutine(ExecuteAttackSequence());
    }

    private IEnumerator ExecuteAttackSequence()
    {
        float rand = Random.value;

        if (rand < 0.4f)
        {
            // Varian 1: Combo Slash (Attack1 -> Attack2)
            yield return boss.StartCoroutine(ComboAttack());
        }
        else if (rand < 0.75f)
        {
            // Varian 2: Dash Slash Kilat (Run -> Attack3)
            yield return boss.StartCoroutine(DashAttack());
        }
        else
        {
            // Varian 3: Heavy Jump Ground Slam (Jump -> Fall -> Attack2)
            yield return boss.StartCoroutine(HeavyGroundSlam());
        }

        // Transisi ke Cooldown State setelah serangan rampung
        boss.ChangeState(new KingAttackCooldownState(boss));
    }

    private IEnumerator ComboAttack()
    {
        // Tebasan 1
        anim.Play("Attack1");
        yield return new WaitForSeconds(0.4f);
        boss.DealDamageInArea(boss.attack1Damage, boss.attackRange);
        yield return new WaitForSeconds(0.3f);

        // Jika player masih di dekatnya, teruskan tebasan Combo 2
        float xDistance = Mathf.Abs(boss.PlayerTransform.position.x - boss.transform.position.x);
        if (xDistance <= boss.attackRange * 1.3f)
        {
            anim.Play("Attack2");
            yield return new WaitForSeconds(0.4f);
            boss.DealDamageInArea(boss.attack2Damage, boss.attackRange * 1.1f);
            yield return new WaitForSeconds(0.4f);
        }
    }

    private IEnumerator DashAttack()
    {
        anim.Play("Run");
        float dashDir = boss.PlayerTransform.position.x > boss.transform.position.x ? 1f : -1f;
        float dashForce = 15f;
        rb.linearVelocity = new Vector2(dashDir * dashForce, rb.linearVelocity.y);

        yield return new WaitForSeconds(0.2f);
        rb.linearVelocity = Vector2.zero;

        anim.Play("Attack3");
        yield return new WaitForSeconds(0.3f);
        boss.DealDamageInArea(boss.attack3Damage, boss.attackRange * 1.4f);
        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator HeavyGroundSlam()
    {
        anim.Play("Jump");
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 7f);
        yield return new WaitForSeconds(0.3f);

        anim.Play("Fall");
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, -12f);

        float landTimer = 0f;
        while (rb.linearVelocity.y < -0.1f && landTimer < 1f)
        {
            landTimer += Time.deltaTime;
            yield return null;
        }

        anim.Play("Attack2");
        yield return new WaitForSeconds(0.2f);
        boss.DealDamageInArea(boss.attack3Damage, boss.attackRange * 1.8f);
        yield return new WaitForSeconds(0.6f);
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

// 5. STATE ATTACK COOLDOWN (NGEREM STAND-OFF SETELAH MEMUKUL)
public class KingAttackCooldownState : KingState
{
    private float timer;

    public KingAttackCooldownState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        anim.Play("Idle");
        rb.linearVelocity = Vector2.zero;
        
        // Cooldown dipangkas di Fase 2
        float cooldown = boss.isPhase2 ? boss.attackCooldown * 0.55f : boss.attackCooldown;
        timer = cooldown;
    }

    public override void LogicUpdate()
    {
        if (boss.PlayerTransform == null) return;

        boss.FaceTarget(boss.PlayerTransform);
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            boss.ChangeState(new KingChaseState(boss));
        }
    }
}

// 6. STATE RAGE INTRO (TRANSISI FASE 2)
public class KingPhase2IntroState : KingState
{
    private float timer;

    public KingPhase2IntroState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        timer = 1.5f;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Attack3"); // Raungan aktivasi rage
        Debug.Log("<color=red>THE KING: Entering PHASE 2! Rage activated.</color>");

        SpriteRenderer sr = boss.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = new Color(1f, 0.5f, 0.5f, 1f);
        }
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            boss.ChangeState(new KingChaseState(boss));
        }
    }
}

// 7. STATE STAGGERED (LUMPUH KARENA POISE HANCUR)
public class KingStaggeredState : KingState
{
    private float timer;

    public KingStaggeredState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        timer = boss.staggerDuration;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Take Hit");
        boss.currentPoise = boss.maxPoise; // Reset poise
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            boss.ChangeState(new KingChaseState(boss));
        }
    }
}

// 8. STATE DEATH (MATI)
public class KingDeathState : KingState
{
    public KingDeathState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        Collider2D col = boss.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        anim.Play("Death");
        Debug.Log("<color=red>THE KING: Defeated! Victory achieved.</color>");

        // Simpan status mati agar tidak respawn
        Enemy baseEnemy = boss.GetComponent<Enemy>();
        if (baseEnemy != null && !string.IsNullOrEmpty(baseEnemy.enemyID))
        {
            WorldStateManager stateManager = ServiceLocator.Get<WorldStateManager>(false);
            if (stateManager != null)
            {
                stateManager.SaveState(baseEnemy.enemyID);
            }
        }
    }
}
