using System.Collections;
using UnityEngine;

// --- STATE MACHINE BASE UNTUK WIZARD ---
public abstract class WizardState
{
    protected EnemyWizardAI wizard;
    protected Rigidbody2D rb;
    protected Animator anim;

    public WizardState(EnemyWizardAI wizard)
    {
        this.wizard = wizard;
        this.rb = wizard.RB;
        this.anim = wizard.Anim;
    }

    public virtual void Enter() { }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
    public virtual void Exit() { }
}

public class EnemyWizardAI : MonoBehaviour
{
    public Rigidbody2D RB { get; private set; }
    public Animator Anim { get; private set; }
    public Transform PlayerTransform { get; private set; }

    [Header("Movement Settings")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3f;
    public float detectionRange = 10f;
    public float minAttackDistance = 4.5f; // Jarak minimum agar tetap menembak (di bawah ini akan kabur/flee)
    public float maxAttackDistance = 7.5f; // Jarak maksimum menembak (di atas ini akan mengejar)

    [Header("Combat Settings")]
    public int attackDamage = 12;
    public float attackCooldown = 2f;
    public LayerMask groundLayer;
    public LayerMask targetLayer;

    [Header("Custom Projectile Prefab (Optional)")]
    public GameObject projectilePrefab; // Jika kosong, proyektil akan di-generate secara prosedural otomatis!

    [Header("Persistence")]
    public string enemyID;

    // FSM Controller
    public WizardState currentState { get; private set; }
    public string currentStateNameDebug; // Mempermudah debug status di Inspector

    private Health health;
    private bool isDead = false;
    public int FacingDirection { get; private set; } = -1; // Default Kiri (-1), Kanan (1) seperti Bringer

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
        // Cari player di scene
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
        ChangeState(new WizardPatrolState(this));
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

    public void ChangeState(WizardState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentStateNameDebug = newState.GetType().Name;
        currentState?.Enter();
    }

    private void HandleDamage(Vector2 sourcePosition)
    {
        if (isDead) return;

        // Cegah interupsi jika sedang dalam status mati
        if (currentState is WizardDeathState) return;

        ChangeState(new WizardStaggeredState(this));
    }

    private void HandleDeath(Vector2 sourcePosition)
    {
        if (isDead) return;
        isDead = true;
        ChangeState(new WizardDeathState(this));
    }

    public void Flip()
    {
        FacingDirection *= -1;
        Vector3 scale = transform.localScale;
        
        // Base sprite Wizard menghadap KIRI (Scale X positif = Kiri, Scale X negatif = Kanan)
        scale.x = Mathf.Abs(scale.x) * (FacingDirection == -1 ? 1 : -1);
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

    // --- LOGIKA SPAWN PROYEKTIL SIHIR ---
    public void SpawnProjectile()
    {
        Vector2 spawnPos = (Vector2)transform.position + new Vector2(FacingDirection * 0.8f, 0.8f);
        
        GameObject projObj;
        if (projectilePrefab != null)
        {
            projObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        }
        else
        {
            // Buat proyektil prosedural otomatis jika prefab tidak diisi di Inspector!
            projObj = new GameObject("WizardProjectile");
            projObj.transform.position = spawnPos;
            
            SpriteRenderer sr = projObj.AddComponent<SpriteRenderer>();
            sr.sprite = CreateDefaultProjectileSprite();
            sr.sortingOrder = 15;

            CircleCollider2D col = projObj.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.2f;

            Rigidbody2D rbProj = projObj.AddComponent<Rigidbody2D>();
            rbProj.bodyType = RigidbodyType2D.Kinematic;
            rbProj.useFullKinematicContacts = true;
        }

        Vector2 dir = new Vector2(FacingDirection, 0f);
        if (PlayerTransform != null)
        {
            // Tembak lurus mengincar dada player (Y + 0.5f)
            Vector2 targetPos = (Vector2)PlayerTransform.position + new Vector2(0f, 0.5f);
            dir = (targetPos - spawnPos).normalized;
        }

        WizardProjectile projectile = projObj.GetComponent<WizardProjectile>();
        if (projectile == null) projectile = projObj.AddComponent<WizardProjectile>();

        projectile.Setup(dir, targetLayer, attackDamage);
    }

    // --- LOGIKA SIHIR LEDAKAN TANAH (GROUND BURST) ---
    public void TriggerGroundBurst()
    {
        StartCoroutine(GroundBurstRoutine());
    }

    private IEnumerator GroundBurstRoutine()
    {
        if (PlayerTransform == null) yield break;

        // Kunci koordinat X-Y pijakan kaki player saat ini
        Vector2 targetPos = PlayerTransform.position;

        // 1. Buat Indikator Merah Tipis sebagai peringatan
        GameObject indicator = new GameObject("BurstIndicator");
        indicator.transform.position = targetPos;
        SpriteRenderer indSR = indicator.AddComponent<SpriteRenderer>();
        indSR.sprite = CreateDefaultBurstIndicatorSprite();
        indSR.color = new Color(1f, 0.1f, 0.1f, 0.7f);
        indSR.sortingOrder = 14;

        yield return new WaitForSeconds(0.6f); // Player diberi waktu 0.6 detik untuk berpindah/jump

        Destroy(indicator);

        // 2. Hasilkan Ledakan Sihir Ungu
        GameObject explosion = new GameObject("WizardExplosion");
        explosion.transform.position = targetPos;
        SpriteRenderer expSR = explosion.AddComponent<SpriteRenderer>();
        expSR.sprite = CreateDefaultExplosionSprite();
        expSR.color = new Color(0.9f, 0.2f, 1f, 0.95f);
        expSR.sortingOrder = 15;
        Destroy(explosion, 0.35f);

        // Cek overlap area kerusakan ledakan
        Collider2D hit = Physics2D.OverlapCircle(targetPos, 1.2f, targetLayer);
        if (hit != null)
        {
            Health playerHealth = hit.GetComponentInChildren<Health>();
            if (playerHealth == null) playerHealth = hit.GetComponent<Health>();

            if (playerHealth != null)
            {
                // Ledakan memberikan damage lebih besar (1.5x)
                playerHealth.ChangeHealth(-Mathf.RoundToInt(attackDamage * 1.5f), targetPos);
                Debug.Log($"[Wizard AI] Ground Burst hit player! Deals {-Mathf.RoundToInt(attackDamage * 1.5f)} damage.");
            }
        }
    }

    // --- RUTIN PEMBUATAN GRAFIS PROSEDURAL RUNTIME ---
    private Sprite CreateDefaultProjectileSprite()
    {
        int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color transparent = new Color(0f, 0f, 0f, 0f);
        Color color = new Color(0.8f, 0.2f, 1f, 1f); // Magic Purple
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - (size / 2f - 0.5f);
                float dy = y - (size / 2f - 0.5f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist < size / 2.2f)
                {
                    tex.SetPixel(x, y, color);
                }
                else
                {
                    tex.SetPixel(x, y, transparent);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
    }

    private Sprite CreateDefaultBurstIndicatorSprite()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color transparent = new Color(0f, 0f, 0f, 0f);
        Color color = new Color(1f, 0f, 0f, 0.8f); // Cincin Merah
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - (size / 2f - 0.5f);
                float dy = y - (size / 2f - 0.5f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist >= size / 2.4f && dist <= size / 2.0f)
                {
                    tex.SetPixel(x, y, color);
                }
                else if (dist < size / 2.4f)
                {
                    tex.SetPixel(x, y, new Color(1f, 0f, 0f, 0.15f)); // Transparan tengah
                }
                else
                {
                    tex.SetPixel(x, y, transparent);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
    }

    private Sprite CreateDefaultExplosionSprite()
    {
        int size = 48;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color transparent = new Color(0f, 0f, 0f, 0f);
        Color color = new Color(0.9f, 0.3f, 1f, 1f); // Ledakan Ungu Menyala
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - (size / 2f - 0.5f);
                float dy = y - (size / 2f - 0.5f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist < size / 2.2f)
                {
                    float factor = 1f - (dist / (size / 2.2f));
                    tex.SetPixel(x, y, new Color(color.r, color.g, color.b, factor));
                }
                else
                {
                    tex.SetPixel(x, y, transparent);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
    }
}

// ==================== WIZARD FSM STATES IMPLEMENTATIONS ====================

// 1. STATE PATROL (PATROLI DENGAN SENSOR RAYCAST)
public class WizardPatrolState : WizardState
{
    private float idleTimer;
    private bool isIdle;

    public WizardPatrolState(EnemyWizardAI wizard) : base(wizard) { }

    public override void Enter()
    {
        isIdle = false;
        anim.Play("Run");
    }

    public override void LogicUpdate()
    {
        if (wizard.PlayerTransform == null) return;

        // Deteksi player
        float distance = Vector2.Distance(wizard.transform.position, wizard.PlayerTransform.position);
        if (distance <= wizard.detectionRange)
        {
            wizard.ChangeState(new WizardChaseState(wizard));
            return;
        }

        if (isIdle)
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                isIdle = false;
                wizard.Flip();
                anim.Play("Run");
            }
        }
        else
        {
            // Deteksi Dinding depan
            Vector2 origin = wizard.transform.position;
            RaycastHit2D wallHit = Physics2D.Raycast(origin, new Vector2(wizard.FacingDirection, 0f), 0.8f, wizard.groundLayer);
            
            // Deteksi Jurang depan-bawah
            Vector2 cliffOrigin = new Vector2(wizard.transform.position.x + (wizard.FacingDirection * 0.5f), wizard.transform.position.y);
            RaycastHit2D cliffHit = Physics2D.Raycast(cliffOrigin, Vector2.down, 1.5f, wizard.groundLayer);

            // Jika mentok dinding atau bertemu jurang, berhenti dan bersiap balik arah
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
        rb.linearVelocity = new Vector2(wizard.FacingDirection * wizard.patrolSpeed, rb.linearVelocity.y);
    }
}

// 2. STATE CHASE (MENJAGA JARAK & FLEE)
public class WizardChaseState : WizardState
{
    private int moveMode; // 1 = mendekat, -1 = kabur (flee), 0 = berhenti/menembak

    public WizardChaseState(EnemyWizardAI wizard) : base(wizard) { }

    public override void Enter()
    {
        anim.Play("Run");
    }

    public override void LogicUpdate()
    {
        if (wizard.PlayerTransform == null) return;

        float distance = Vector2.Distance(wizard.transform.position, wizard.PlayerTransform.position);

        // Jika player keluar dari batas deteksi
        if (distance > wizard.detectionRange * 1.3f)
        {
            wizard.ChangeState(new WizardPatrolState(wizard));
            return;
        }

        // Tentukan mode pergerakan untuk menjaga jarak ideal
        if (distance > wizard.maxAttackDistance)
        {
            // Player terlalu jauh, mendekat
            moveMode = 1;
            wizard.FaceTarget(wizard.PlayerTransform);
            anim.Play("Run");
        }
        else if (distance < wizard.minAttackDistance)
        {
            // Player terlalu dekat, kabur mundur (Flee)
            moveMode = -1;
            
            // Hadapkan wajah tetap menghadap player agar sihir tetap mengarah ke player saat kabur mundur!
            wizard.FaceTarget(wizard.PlayerTransform);
            
            // Pastikan kabur tidak menabrak dinding belakang atau jurang belakang
            Vector2 checkOrigin = new Vector2(wizard.transform.position.x - (wizard.FacingDirection * 0.5f), wizard.transform.position.y);
            RaycastHit2D wallBack = Physics2D.Raycast(wizard.transform.position, new Vector2(-wizard.FacingDirection, 0f), 0.8f, wizard.groundLayer);
            RaycastHit2D cliffBack = Physics2D.Raycast(checkOrigin, Vector2.down, 1.5f, wizard.groundLayer);

            if (wallBack.collider != null || cliffBack.collider == null)
            {
                // Terjebak di sudut/jurang belakang, terpaksa berhenti dan menembak saja
                moveMode = 0;
                anim.Play("Idle");
            }
            else
            {
                anim.Play("Run");
            }
        }
        else
        {
            // Jarak sudah ideal, berhenti dan mulai menyerang!
            moveMode = 0;
            wizard.FaceTarget(wizard.PlayerTransform);
            wizard.ChangeState(new WizardAttackState(wizard));
        }
    }

    public override void PhysicsUpdate()
    {
        if (wizard.PlayerTransform == null) return;

        if (moveMode == 1)
        {
            // Jalan maju ke arah player
            rb.linearVelocity = new Vector2(wizard.FacingDirection * wizard.chaseSpeed, rb.linearVelocity.y);
        }
        else if (moveMode == -1)
        {
            // Jalan mundur menjauhi player (FacingDirection dikali negatif)
            rb.linearVelocity = new Vector2(-wizard.FacingDirection * wizard.chaseSpeed * 0.8f, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }
}

// 3. STATE ATTACK (MAGIC PROJECTILE & GROUND BURST)
public class WizardAttackState : WizardState
{
    private Coroutine attackCoroutine;

    public WizardAttackState(EnemyWizardAI wizard) : base(wizard) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        attackCoroutine = wizard.StartCoroutine(ExecuteAttack());
    }

    private IEnumerator ExecuteAttack()
    {
        float rand = Random.value;

        if (rand < 0.5f)
        {
            // Serangan 1: Proyektil Bola Sihir (Attack1)
            anim.Play("Attack1");
            Debug.Log("[Wizard FSM] Memilih Attack 1: Magic Missile");
            
            yield return new WaitForSeconds(0.4f); // Tunggu sampai frame pelepasan sihir
            wizard.SpawnProjectile();
            
            yield return new WaitForSeconds(0.4f); // Selesaikan animasi
        }
        else
        {
            // Serangan 2: Ledakan Portal Tanah (Attack2)
            anim.Play("Attack2");
            Debug.Log("[Wizard FSM] Memilih Attack 2: Ground Burst");

            yield return new WaitForSeconds(0.3f);
            wizard.TriggerGroundBurst(); // Memicu ledakan dengan indikator peringatan

            yield return new WaitForSeconds(0.5f); // Selesaikan animasi
        }

        wizard.ChangeState(new WizardCooldownState(wizard));
    }

    public override void Exit()
    {
        if (attackCoroutine != null)
        {
            wizard.StopCoroutine(attackCoroutine);
        }
        rb.linearVelocity = Vector2.zero;
    }
}

// 4. STATE COOLDOWN (COOLDOWN ATTACK)
public class WizardCooldownState : WizardState
{
    private float timer;

    public WizardCooldownState(EnemyWizardAI wizard) : base(wizard) { }

    public override void Enter()
    {
        anim.Play("Idle");
        rb.linearVelocity = Vector2.zero;
        timer = wizard.attackCooldown;
    }

    public override void LogicUpdate()
    {
        if (wizard.PlayerTransform == null) return;

        wizard.FaceTarget(wizard.PlayerTransform);
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            wizard.ChangeState(new WizardChaseState(wizard));
        }
    }
}

// 5. STATE STAGGERED (LUMPUH KARENA HIT)
public class WizardStaggeredState : WizardState
{
    private float timer;

    public WizardStaggeredState(EnemyWizardAI wizard) : base(wizard) { }

    public override void Enter()
    {
        timer = 0.4f;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Take Hit"); // Akan otomatis fallback ke Idle jika clip kosong
        
        // Efek kedip merah
        SpriteRenderer sr = wizard.GetComponentInChildren<SpriteRenderer>();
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
            wizard.ChangeState(new WizardChaseState(wizard));
        }
    }

    public override void Exit()
    {
        SpriteRenderer sr = wizard.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.white;
        }
    }
}

// 6. STATE DEATH (MATI PERMANEN)
public class WizardDeathState : WizardState
{
    public WizardDeathState(EnemyWizardAI wizard) : base(wizard) { }

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f; // Matikan gravitasi agar mayat tidak jatuh menembus tanah!

        Collider2D col = wizard.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        anim.Play("Death");
        Debug.Log("<color=red>[Wizard FSM] Wizard defeated!</color>");

        // Simpan status mati
        WorldStateManager stateManager = ServiceLocator.Get<WorldStateManager>(false);
        if (stateManager != null && !string.IsNullOrEmpty(wizard.enemyID))
        {
            stateManager.SaveState(wizard.enemyID);
        }
    }
}
