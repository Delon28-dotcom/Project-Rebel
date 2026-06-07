using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Rigidbody2D RB { get; private set; }
    public EnemyStateMachine StateMachine { get; private set; }
    public EnemySenses Senses { get; private set; }
    
    // Referensi Animasi
    public Animator Anim { get; private set; }

    [field: SerializeField] public EnemyConfig Config { get; private set; }

    public int FacingDirection { get; private set; } = -1; // Default Kiri (Bringer)

    private void Awake()
    {
        RB = GetComponent<Rigidbody2D>();
        Senses = GetComponent<EnemySenses>();
        Anim = GetComponentInChildren<Animator>(); // Mengambil animator dari anak objek (Sprites)
        StateMachine = new EnemyStateMachine();
    }

    private void Start()
    {
        StateMachine.Initialize(new EnemyPatrolState(this));
    }

    private void Update()
    {
        if (StateMachine.CurrentState != null)
            StateMachine.CurrentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        if (StateMachine.CurrentState != null)
            StateMachine.CurrentState.PhysicsUpdate();
    }

    public void Flip()
    {
        FacingDirection *= -1; 
        Vector3 scale = transform.localScale;
        scale.x *= -1; 
        transform.localScale = scale;
    }

    // Fungsi baru untuk melihat arah pemain
    public void FaceTarget(Transform target)
    {
        float offset = target.position.x - transform.position.x;
        int targetDirection = offset > 0 ? 1 : -1;

        if (targetDirection != FacingDirection)
        {
            Flip();
        }
    }
}