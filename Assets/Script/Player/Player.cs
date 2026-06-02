using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody2D rb;
    public PlayerInput playerInput;
    public Animator anim;
    public CapsuleCollider2D playerCollider;

    [Header("Movement Variables")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 15f;
    public float jumpCutMultiplier = 0.5f;

    [Header("Gravity Variables")]
    public float normalGravity = 6f;
    public float fallGravity = 12f;
    public float jumpGravity = 4f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.5f;
    public LayerMask groundLayer;
    public bool isGrounded;

    [Header("Roll Settings")]
    public float slideSpeed = 10f; 
    public float slideDuration = 0.6f;
    public float slideStopDuration = 0.2f;
    public float slideHeight = 0.8f; 
    public float rollVisualCorrection = 0f;

    [Header("Ceiling Check")]
    public Transform headCheck;
    public float headCheckRadius = 0.2f;

    [Header("Attack Settings (Temporary)")]
    public int damage = 3;
    public float attackRadius = 0.5f;
    public Transform attackPoint;
    public LayerMask enemyLayer;

    // --- FSM STATES ---
    public PlayerState CurrentState { get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerRollState RollState { get; private set; }

    // --- INPUT PROPERTIES ---
    public Vector2 MoveInput { get; private set; }
    public bool JumpPressed { get; set; }
    public bool JumpReleased { get; set; }
    public bool RunPressed { get; private set; }
    public bool RollPressed { get; set; }
    
    public int facingDirection = 1;
    private float normalHeight;
    private Vector2 normalOffset;

    void Awake()
    {
        // Inisialisasi States di Awake agar dibuat paling awal sebelum frame pertama
        IdleState = new PlayerIdleState(this);
        MoveState = new PlayerMoveState(this);
        JumpState = new PlayerJumpState(this);
        RollState = new PlayerRollState(this);
    }

    void Start()
    {
        if (rb != null) rb.gravityScale = normalGravity;
        
        if (playerCollider != null)
        {
            normalHeight = playerCollider.size.y;
            normalOffset = playerCollider.offset;
        }

        // Mulai game dalam status Idle
        ChangeState(IdleState);
    }

    void Update()
    {
        if (anim == null || playerCollider == null || headCheck == null) return;
        
        // Tameng anti-error jika state belum siap
        if (CurrentState == null) return; 

        CurrentState.LogicUpdate();
        HandleAnimations();
    }

    void FixedUpdate()
    {
        if (rb == null || groundCheck == null) return;

        // Tameng anti-error
        if (CurrentState == null) return;

        CheckGrounded();
        ApplyVariableGravity();
        
        CurrentState.PhysicsUpdate();
    }

    public void ChangeState(PlayerState newState)
    {
        if (CurrentState != null) CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }

    // --- HELPER METHODS ---

    public void SetColliderNormal()
    {
        playerCollider.size = new Vector2(playerCollider.size.x, normalHeight);
        playerCollider.offset = normalOffset;
    }

    public void SetColliderSlide()
    {
        float bottomEdge = normalOffset.y - (normalHeight / 2f);
        Vector2 calculatedSlideOffset = new Vector2(normalOffset.x, bottomEdge + (slideHeight / 2f) + rollVisualCorrection);
        playerCollider.size = new Vector2(playerCollider.size.x, slideHeight);
        playerCollider.offset = calculatedSlideOffset;
    }

    private void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void ApplyVariableGravity()
    {
        if (rb.linearVelocity.y < -0.1f) rb.gravityScale = fallGravity;
        else if (rb.linearVelocity.y > 0.1f) rb.gravityScale = jumpGravity;
        else rb.gravityScale = normalGravity;
    }

    public void Flip()
    {
        if (MoveInput.x > 0.1f) facingDirection = 1;
        else if (MoveInput.x < -0.1f) facingDirection = -1;
        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    private void HandleAnimations()
    {
        try {
            anim.SetBool("Grounded", isGrounded); 
            anim.SetFloat("AirSpeedY", rb.linearVelocity.y); 
        } catch { }
    }

    // --- INPUT SYSTEM METHODS ---
    public void OnMove(InputValue value) { MoveInput = value.Get<Vector2>(); }
    
    public void OnJump(InputValue value) { 
        JumpPressed = value.isPressed; 
        JumpReleased = !value.isPressed; 
    }
    
    public void OnRun(InputValue value) { RunPressed = value.isPressed; }
    
    public void OnRoll(InputValue value) { RollPressed = value.isPressed; }

    // --- FUNGSI SERANGAN (BARU) ---
    public void OnAttack(InputValue value)
    {
        // Mencegah error jika belum membuat Attack Point di Unity
        if (attackPoint == null) return;

        // Hanya deteksi serangan saat tombol DITEKAN, abaikan saat DILEPAS
        // (Ini akan memperbaiki bug "dua kali hit" yang disebutkan di akhir video)
        if (value.isPressed)
        {
            Collider2D enemy = Physics2D.OverlapCircle(attackPoint.position, attackRadius, enemyLayer);

            if (enemy != null)
            {
                Health enemyHealth = enemy.gameObject.GetComponent<Health>();
                
                if (enemyHealth != null)
                {
                    enemyHealth.ChangeHealth(-damage); 
                }
            }
        }
    }

    // --- GIZMOS (GARIS BANTU VISUAL DI EDITOR) ---
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null) { Gizmos.color = Color.red; Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius); }
        if (headCheck != null) { Gizmos.color = Color.blue; Gizmos.DrawWireSphere(headCheck.position, headCheckRadius); }
        
        // Garis bantu kuning untuk melihat radius serangan pedang
        if (attackPoint != null) 
        { 
            Gizmos.color = Color.yellow; 
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius); 
        }
    }
}