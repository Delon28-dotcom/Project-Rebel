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

    [Header("References")]
    public Transform attackPoint;

    [Header("Poise Settings")]
    public float maxPoise = 100f;
    public float staggerDuration = 0.8f;
    public float currentPoise { get; set; }

    [Header("Phase 2")]
    public float phase2HealthPercent = 0.5f;
    public bool isPhase2 { get; private set; } = false;

    [Header("Aarakocra (Ancient Creature) Settings")]
    public RuntimeAnimatorController aarakocraController;
    public int aarakocraMaxHealth = 300;
    public int aarakocraAttack1Damage = 30;
    public int aarakocraAttack2Damage = 45;
    public float aarakocraAttackRange = 5.5f;
    public float aarakocraScaleMultiplier = 1.5f;
    public bool isAarakocra { get; private set; } = false;

    public Vector3 originalScale { get; private set; }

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
        originalScale = transform.localScale;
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

        // PENGAMAN MUTLAK: Paksa attackRange minimal 3.0f
        if (attackRange < 3.0f)
        {
            attackRange = 3.0f;
        }

        // PENGAMAN MUTLAK: Paksa aarakocraAttackRange minimal 5.5f
        if (aarakocraAttackRange < 5.0f)
        {
            aarakocraAttackRange = 5.5f;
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
        // Pengaman: Fase 2 hanya aktif untuk wujud manusia King
        if (isPhase2 || isAarakocra || health == null) return;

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
        if (currentState is KingTransformationState || currentState is AarakocraSpawnState) return;

        currentPoise -= 20f;

        // Hanya terkejut/staggered jika poise pecah
        if (currentPoise <= 0 && 
            currentState is not KingAttackState && 
            currentState is not AarakocraAttackState &&
            currentState is not KingIntroState && 
            currentState is not KingPhase2IntroState &&
            currentState is not KingTransformationState &&
            currentState is not AarakocraSpawnState &&
            currentState is not KingDeathState)
        {
            if (isAarakocra)
            {
                ChangeState(new AarakocraStaggeredState(this));
            }
            else
            {
                ChangeState(new KingStaggeredState(this));
            }
        }
    }

    private void HandleDeath(Vector2 sourcePosition)
    {
        if (isDead) return;
        if (currentState is KingTransformationState || currentState is AarakocraSpawnState) return;

        if (!isAarakocra)
        {
            // TRANSFORMASI ke Ancient Creature (bukan mati sesungguhnya)!
            // Beritahu BossTriggerBGM agar TIDAK menghentikan BGM Boss.
            BossTriggerBGM bossBGM = GetComponent<BossTriggerBGM>();
            if (bossBGM == null) bossBGM = GetComponentInParent<BossTriggerBGM>();
            if (bossBGM == null) bossBGM = FindFirstObjectByType<BossTriggerBGM>();
            if (bossBGM != null)
            {
                bossBGM.suppressNextDeathRestore = true;
                Debug.Log("[EnemyKingAI] Transformasi! BGM Boss dikunci agar tetap berbunyi saat menjadi Aarakocra.");
            }

            isAarakocra = true;
            ChangeState(new KingTransformationState(this));
        }
        else
        {
            // Mati Permanen!
            isDead = true;
            ChangeState(new KingDeathState(this));
        }
    }

    public void FaceTarget(Transform target)
    {
        float offset = target.position.x - transform.position.x;
        if (Mathf.Abs(offset) < 0.3f) return;

        int targetDirection = offset > 0 ? 1 : -1;
        
        // Aset sprite default menghadap KANAN (scale.x positif = kanan / 1, scale.x negatif = kiri / -1)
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
                Debug.Log($"THE KING / AARAKOCRA: Hit Player! Deals {-damageAmount} damage.");
            }
        }
    }
}
// ==================== FSM STATES IMPLEMENTATIONS ====================

// 1. STATE IDLE (KING HUMAN)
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

        // Pemicu Lagu Pertarungan Boss
        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.PlayBossBGM();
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

        // Jika masuk jarak serang horizontal & sejajar secara vertikal
        if (xDistance <= boss.attackRange && yDistance <= 3.5f)
        {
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

// 7. STATE STAGGERED (LUMPUH KARENA POISE HANCUR - KING HUMAN)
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

// ==================== NEW TRANSFORMATION & ANCIENT CREATURE STATES ====================

// 8. STATE TRANSFORMATION (PERUBAHAN WUJUD)
public class KingTransformationState : KingState
{
    private float timer;
    private SpriteRenderer sr;

    public KingTransformationState(EnemyKingAI boss) : base(boss)
    {
        sr = boss.GetComponentInChildren<SpriteRenderer>();
    }

    public override void Enter()
    {
        timer = 2.0f;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f; // Boss melayang

        anim.Play("Death");
        Debug.Log("<color=purple>THE KING: HP mencapai 0! Bermutasi menjadi Ancient Creature...</color>");
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;

        // Efek kedipan putih transisi mutasi
        if (sr != null)
        {
            float flash = Mathf.PingPong(Time.time * 12f, 1f);
            sr.color = new Color(1f, 0.6f, 0.6f, flash);
        }

        if (timer <= 0f)
        {
            boss.ChangeState(new AarakocraSpawnState(boss));
        }
    }

    public override void Exit()
    {
        if (sr != null)
        {
            sr.color = Color.white; // Kembalikan warna normal
        }
    }
}

// 9. STATE AARAKOCRA SPAWN (INISIALISASI WUJUD BARU & HEAL HP)
public class AarakocraSpawnState : KingState
{
    public AarakocraSpawnState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f; // Anti Gravitasi (Melayang penuh)

        // Tukar Animator Controller ke Aarakocra
        if (boss.aarakocraController != null)
        {
            anim.runtimeAnimatorController = boss.aarakocraController;
        }
        else
        {
            Debug.LogError("[EnemyKingAI] Aarakocra Animator Controller belum ditarik di Inspector script!");
        }
        // Perbesar ukuran wujud Aarakocra berdasarkan pengali skala
        Vector3 targetScale = boss.originalScale * boss.aarakocraScaleMultiplier;
        targetScale.x = targetScale.x * (boss.transform.localScale.x > 0 ? 1 : -1);
        boss.transform.localScale = targetScale;

        // Jadikan collider sebagai Trigger agar wujud melayang bisa menembus tangga/platform
        Collider2D col = boss.GetComponent<Collider2D>();
        if (col == null) col = boss.GetComponentInChildren<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        // Pulihkan HP penuh untuk wujud baru menggunakan aarakocraMaxHealth
        Health hp = boss.GetComponent<Health>();
        if (hp == null) hp = boss.GetComponentInChildren<Health>();
        if (hp != null)
        {
            hp.maxHealth = boss.aarakocraMaxHealth;
            hp.health = boss.aarakocraMaxHealth;
            hp.OnHealthChanged?.Invoke();
        }

        anim.Play("Wooden Aarakocra Idle Animation");
        Debug.Log("<color=purple>ANCIENT CREATURE: Wujud Wooden Aarakocra terbangkitkan!</color>");
    }

    public override void LogicUpdate()
    {
        boss.ChangeState(new AarakocraChaseState(boss));
    }
}

// 10. STATE AARAKOCRA CHASE (MELAYANG MENGEJAR PLAYER)
public class AarakocraChaseState : KingState
{
    public AarakocraChaseState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        anim.Play("Wooden Aarakocra Idle Animation");
        rb.gravityScale = 0f;
    }

    public override void LogicUpdate()
    {
        if (boss.PlayerTransform == null) return;

        float distance = Vector2.Distance(boss.transform.position, boss.PlayerTransform.position);
        boss.FaceTarget(boss.PlayerTransform);

        // Cetak log diagnostik saat player mendekati Aarakocra
        if (distance < boss.aarakocraAttackRange * 1.5f)
        {
            Debug.Log($"[Aarakocra FSM] Player mendekat! Jarak: {distance:F2} (Target <= {boss.aarakocraAttackRange:F2})");
        }

        // Masuk jarak serang Aarakocra
        if (distance <= boss.aarakocraAttackRange)
        {
            Debug.Log($"[Aarakocra FSM] Jarak masuk target! Mengubah state ke AarakocraAttackState.");
            boss.ChangeState(new AarakocraAttackState(boss));
        }
    }

    public override void PhysicsUpdate()
    {
        if (boss.PlayerTransform == null) return;

        // Terbang melayang secara 2D mengejar Player (Sumbu X dan Y) - Lebih tinggi di atas player
        Vector2 targetPos = new Vector2(boss.PlayerTransform.position.x, boss.PlayerTransform.position.y + 3.0f);
        Vector2 moveDir = (targetPos - (Vector2)boss.transform.position).normalized;
        
        float flySpeed = boss.runSpeed * 0.85f;
        rb.linearVelocity = moveDir * flySpeed;
    }
}

// 11. STATE AARAKOCRA ATTACK (MENYERANG MELAYANG)
public class AarakocraAttackState : KingState
{
    private Coroutine attackCoroutine;

    public AarakocraAttackState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        Debug.Log("[Aarakocra FSM] Memulai eksekusi serangan!");
        attackCoroutine = boss.StartCoroutine(ExecuteAarakocraAttack());
    }

    private IEnumerator ExecuteAarakocraAttack()
    {
        float rand = Random.value;
        float startY = boss.transform.position.y;

        if (rand < 0.5f)
        {
            Debug.Log($"[Aarakocra FSM] Memilih Attack 1 (Swoop Claw). Y awal: {startY}");
            // Serangan Varian 1: Menukik Mencakar (Attack 1)
            anim.Play("Wooden Aarakocra Attack 1Animation");
            
            // Menukik langsung menargetkan posisi player saat ini
            Vector2 swoopDir = (boss.PlayerTransform.position - boss.transform.position).normalized;
            rb.linearVelocity = swoopDir * 10f; // Menukik cepat

            yield return new WaitForSeconds(0.4f);
            rb.linearVelocity = Vector2.zero;
            boss.DealDamageInArea(boss.aarakocraAttack1Damage, boss.attackRange * 1.3f);
        }
        else
        {
            Debug.Log($"[Aarakocra FSM] Memilih Attack 2 (Wing Slash). Y awal: {startY}");
            // Serangan Varian 2: Sabetan Ganda Sayap (Attack 2)
            anim.Play("Wooden Aarakocra Attack 2 Animation");
            
            // Menukik menyerang player
            Vector2 swoopDir = (boss.PlayerTransform.position - boss.transform.position).normalized;
            rb.linearVelocity = swoopDir * 8f; // Sedikit lebih lambat untuk sabetan sayap

            yield return new WaitForSeconds(0.4f);
            rb.linearVelocity = Vector2.zero;
            boss.DealDamageInArea(boss.aarakocraAttack2Damage, boss.attackRange * 1.5f);
        }

        // TERBANG KEMBALI KE POSISI Y AWAL (DIATAS PLAYER)
        Debug.Log($"[Aarakocra FSM] Menukik selesai. Terbang kembali ke Y awal: {startY}");
        rb.linearVelocity = new Vector2(0f, 6f); // Terbang naik kembali
        
        float safetyTimeout = 0.8f;
        while (boss.transform.position.y < startY && safetyTimeout > 0f)
        {
            safetyTimeout -= Time.deltaTime;
            yield return null;
        }
        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(0.3f);
        boss.ChangeState(new AarakocraCooldownState(boss));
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

// 12. STATE AARAKOCRA COOLDOWN (MELAYANG STATIS JEDA)
public class AarakocraCooldownState : KingState
{
    private float timer;

    public AarakocraCooldownState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        anim.Play("Wooden Aarakocra Idle Animation");
        rb.linearVelocity = Vector2.zero;
        timer = boss.attackCooldown * 0.75f;
    }

    public override void LogicUpdate()
    {
        if (boss.PlayerTransform == null) return;

        boss.FaceTarget(boss.PlayerTransform);
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            boss.ChangeState(new AarakocraChaseState(boss));
        }
    }
}

// 13. STATE STAGGERED AARAKOCRA
public class AarakocraStaggeredState : KingState
{
    private float timer;

    public AarakocraStaggeredState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        timer = boss.staggerDuration;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Wooden Aarakocra Idle Animation"); // Tidak ada Take Hit, gunakan Idle flapping
        
        // Buat kedipan merah sebagai penanda hit
        SpriteRenderer sr = boss.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.red;
        }

        boss.currentPoise = boss.maxPoise;
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            boss.ChangeState(new AarakocraChaseState(boss));
        }
    }

    public override void Exit()
    {
        SpriteRenderer sr = boss.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.white; // Kembalikan warna wujud normal
        }
    }
}

// 14. STATE DEATH (MATI PERMANEN)
public class KingDeathState : KingState
{
    public KingDeathState(EnemyKingAI boss) : base(boss) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 1f; // Kembalikan gravitasi agar jatuh ke tanah

        Collider2D col = boss.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (boss.isAarakocra)
        {
            // Karena Aarakocra tidak memiliki sprite mati, kita buat efek melarut memudar (Fade Out)
            boss.StartCoroutine(FadeOutAndDestroy());
        }
        else
        {
            anim.Play("Death");
        }

        Debug.Log("<color=red>THE KING / ANCIENT CREATURE: Permanently Defeated!</color>");

        // Kembalikan ke BGM level biasa setelah menang
        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.RestoreLevelBGM();
        }

        // Simpan status mati permanen agar tidak respawn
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

    private IEnumerator FadeOutAndDestroy()
    {
        SpriteRenderer sr = boss.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            float alpha = 1f;
            while (alpha > 0f)
            {
                alpha -= Time.deltaTime;
                sr.color = new Color(1f, 0.5f, 0.5f, alpha);
                yield return null;
            }
        }
        boss.gameObject.SetActive(false); // Sembunyikan GameObject boss

        // Setelah Aarakocra kalah, picu transisi ke scene Credits
        RoomTransitionManager transitionManager = ServiceLocator.Get<RoomTransitionManager>(false);
        if (transitionManager != null)
        {
            transitionManager.EnterRoom("Credits", "");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Credits");
        }
    }
}
