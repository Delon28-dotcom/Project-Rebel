using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Rigidbody2D RB { get; private set; }
    public Animator Anim { get; private set; }
    
    // KOREKSI 1: Mengembalikan SerializeField agar file Bringer_Config bisa dimasukkan di Inspector
    [field: SerializeField] public EnemyConfig Config { get; private set; }
    
    public Enemy_Combat Combat { get; private set; }
    
    // KOREKSI 2: Menyamakan ejaan menjadi EnemySenses (tanpa underscore)
    public EnemySenses Senses { get; private set; }

    public EnemyStateMachine StateMachine { get; private set; }

    public int FacingDirection { get; private set; } = -1; // Default Kiri (Bringer)

    [Header("Persistence")]
    public string enemyID;

    private void Awake()
    {
        RB = GetComponent<Rigidbody2D>();
        Senses = GetComponent<EnemySenses>();
        Anim = GetComponentInChildren<Animator>(); // Mengambil animator dari anak objek (Sprites)
        
        // KOREKSI 3: Mengambil komponen Combat yang menempel pada objek ini
        Combat = GetComponent<Enemy_Combat>();
        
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

    private float highestFallY;
    private bool wasInAir;

    private void Update()
    {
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
                    Health enemyHealth = GetComponentInChildren<Health>();
                    if (enemyHealth == null)
                    {
                        enemyHealth = GetComponent<Health>();
                    }

                    if (enemyHealth != null && enemyHealth.health > 0)
                    {
                        // Jatuh terlalu tinggi (>= 5 unit/tile), langsung mati
                        enemyHealth.ChangeHealth(-enemyHealth.health, transform.position);
                    }
                }
                wasInAir = false;
            }
        }
    }

    private void FixedUpdate()
    {
        StateMachine.CurrentState?.PhysicsUpdate();
    }

    public void Flip()
    {
        FacingDirection *= -1; 
        Vector3 scale = transform.localScale;
        
        // Logika Absolut: Mengikat visual secara ketat pada FacingDirection
        // Karena base sprite menghadap kiri, nilai X positif = hadap kiri (-1), X negatif = hadap kanan (1)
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