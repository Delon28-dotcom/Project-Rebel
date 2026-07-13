using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Rigidbody2D RB { get; private set; }
    public Animator Anim { get; private set; }
    
    // KOREKSI 1: Mengembalikan SerializeField agar file Bringer_Config bisa dimasukkan di Inspector
    [field: SerializeField] public EnemyConfig Config { get; private set; }
    
    public Enemy_Combat Combat { get; private set; }
    public EnemySenses Senses { get; private set; }
    public EnemyStateMachine StateMachine { get; private set; }
    
    // KOREKSI TAMBAHAN: Menyimpan referensi Health agar tidak memberatkan memori saat Update
    public Health EnemyHealth { get; private set; }

    public int FacingDirection { get; private set; } = -1; // Default Kiri (Bringer)

    [Header("Persistence")]
    public string enemyID;

    private float highestFallY;
    private bool wasInAir;

    private void Awake()
    {
        RB = GetComponent<Rigidbody2D>();
        Senses = GetComponent<EnemySenses>();
        Anim = GetComponentInChildren<Animator>(); 
        Combat = GetComponent<Enemy_Combat>();
        
        // Mengambil referensi Health satu kali saja saat game mulai
        EnemyHealth = GetComponentInChildren<Health>();
        if (EnemyHealth == null)
        {
            EnemyHealth = GetComponent<Health>();
        }
        
        StateMachine = new EnemyStateMachine();
    }

    private void Start()
    {
        WorldStateManager stateManager = ServiceLocator.Get<WorldStateManager>(false);
        if (stateManager != null && !string.IsNullOrEmpty(enemyID) && stateManager.HasState(enemyID))
        {
            Destroy(gameObject);
            return;
        }

        StateMachine.Initialize(new EnemyPatrolState(this));
    }

    private void Update()
    {
        // ==========================================
        // KOREKSI UTAMA: GEMBOK KEMATIAN MENGHENTIKAN PEMBAJAKAN AI
        // ==========================================
        if (EnemyHealth != null && EnemyHealth.health <= 0)
        {
            return; // HENTIKAN LOGIKA AI JIKA MATI! Animasi Death tidak akan ditimpa Idle lagi.
        }

        StateMachine.CurrentState?.LogicUpdate();

        // LOGIKA JATUH MATI (5 TILE / 5 UNIT FISIKA)
        if (Senses != null && RB != null)
        {
            bool inAir = Senses.IsAtCliff() && RB.linearVelocity.y < -0.1f;
            if (inAir)
            {
                if (!wasInAir)
                {
                    highestFallY = transform.position.y;
                    wasInAir = true;
                }
                else
                {
                    highestFallY = Mathf.Max(highestFallY, transform.position.y);
                }
            }
            else if (wasInAir && RB.linearVelocity.y >= -0.1f)
            {
                // Mendarat! Hitung jarak jatuh
                float fallDistance = highestFallY - transform.position.y;
                if (fallDistance >= 5.0f)
                {
                    // Dioptimasi: Menggunakan EnemyHealth yang sudah dicatat di Awake
                    if (EnemyHealth != null && EnemyHealth.health > 0)
                    {
                        // Jatuh terlalu tinggi (>= 5 unit/tile), langsung mati
                        EnemyHealth.ChangeHealth(-EnemyHealth.health, transform.position);
                    }
                }
                wasInAir = false;
            }
        }
    }

    private void FixedUpdate()
    {
        // GEMBOK KEMATIAN FISIKA
        if (EnemyHealth != null && EnemyHealth.health <= 0)
        {
            // Memastikan musuh tidak terus meluncur di lantai saat mati, tapi gravitasi tetap jalan
            RB.linearVelocity = new Vector2(0, RB.linearVelocity.y);
            return; 
        }

        StateMachine.CurrentState?.PhysicsUpdate();
    }

    public void Flip()
    {
        FacingDirection *= -1; 
        Vector3 scale = transform.localScale;
        
        // Logika Absolut: Mengikat visual secara ketat pada FacingDirection
        scale.x = Mathf.Abs(scale.x) * (FacingDirection == -1 ? 1 : -1); 
        
        transform.localScale = scale;
    }

    // Fungsi untuk melihat arah pemain
    public void FaceTarget(Transform target)
    {
        float offset = target.position.x - transform.position.x;
        int targetDirection = offset > 0 ? 1 : -1;

        if (targetDirection != FacingDirection)
        {
            Flip();
        }
    }

    public void OnAnimationFinished() 
    {
        StateMachine.CurrentState?.OnAnimationFinished();
    }
}