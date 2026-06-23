using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Core Components")]
    public Combat combat; 
    public Magic magic; 
    public Health health; 
    public Rigidbody2D rb;
    public PlayerInput playerInput;
    public Animator anim;
    public CapsuleCollider2D playerCollider;
    
    // VARIABEL DAMAGE SUDAH DIDAPATKAN (DI-ASSIGN) DI AWAKE
    public Damage damage; 

    [Header("Movement Variables")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 15f;
    public float jumpCutMultiplier = 0.5f;

    [Header("Wall Jump Settings")] // TAMBAHAN BARU
    public float wallJumpUpForce = 15f; // Angka ini muncul di Inspector

    [Header("Gravity Variables")]
    public float normalGravity = 6f;
    public float fallGravity = 12f;
    public float jumpGravity = 4f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f; 
    public LayerMask groundLayer;
    public bool isGrounded;

    [Header("Wall Check")]
    public Transform wallCheck;
    public float wallCheckRadius = 0.5f;
    public bool IsTouchingWall { get; private set; } 

    [Header("Roll Settings")]
    public float slideSpeed = 10f; 
    public float slideDuration = 0.6f;
    public float slideStopDuration = 0.2f;
    public float slideHeight = 0.8f; 
    public float rollVisualCorrection = 0f;

    [Header("Ceiling Check")]
    public Transform headCheck;
    public float headCheckRadius = 0.2f;

    // --- FSM STATES ---
    public PlayerState CurrentState { get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerRollState RollState { get; private set; }
    public PlayerAttackState AttackState { get; private set; } 
    public PlayerSpellcastState SpellcastState { get; private set; } 
    public PlayerWallJumpState WallJumpState { get; private set; }
    public PlayerWallSlideState WallSlideState { get; private set; }
    public PlayerDamagedState damagedState;
    public PlayerDeathState deathState;

    // --- INPUT PROPERTIES ---
    public Vector2 MoveInput { get; private set; }
    public bool JumpPressed { get; set; }
    public bool JumpReleased { get; set; }
    public bool RunPressed { get; private set; }
    public bool RollPressed { get; set; }
    public bool AttackPressed { get; set; } 
    public bool SpellcastPressed { get; set; } 
    
    public int facingDirection = 1;
    private float normalHeight;
    private Vector2 normalOffset;

    void Awake()
    {
        // KOREKSI MUTLAK: Mengambil referensi Damage dari objek anak tempat Sprite berada.
        // Jika tidak ada ini, PlayerDamagedState akan error NullReference!
        damage = GetComponentInChildren<Damage>();
        
        // Pastikan variabel komponen inti lain juga tidak kosong
        if (anim == null) anim = GetComponentInChildren<Animator>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        // Inisialisasi States
        IdleState = new PlayerIdleState(this);
        MoveState = new PlayerMoveState(this);
        JumpState = new PlayerJumpState(this);
        RollState = new PlayerRollState(this);
        AttackState = new PlayerAttackState(this); 
        SpellcastState = new PlayerSpellcastState(this); 
        WallJumpState = new PlayerWallJumpState(this); 
        WallSlideState = new PlayerWallSlideState(this);
        damagedState = new PlayerDamagedState(this);
        deathState = new PlayerDeathState(this);
    }

    void Start()
    {
        if (rb != null) rb.gravityScale = normalGravity;
        if (playerCollider != null)
        {
            normalHeight = playerCollider.size.y;
            normalOffset = playerCollider.offset;
        }
        ChangeState(IdleState);
    }

    void Update()
    {
        if (anim == null || playerCollider == null || headCheck == null) return;
        
        // BYPASS: PAKSA WALL JUMP DARI STATE MANAPUN
        if (JumpPressed && IsTouchingWall && !isGrounded)
        {
            ChangeState(WallJumpState);
            JumpPressed = false; 
            return; 
        }

        if (CurrentState != null) CurrentState.LogicUpdate();
        HandleAnimations();
    }

    void FixedUpdate()
    {
        if (rb == null || groundCheck == null) return;
        
        CheckGrounded();
        CheckForWalls(); 
        ApplyVariableGravity();
        
        if (CurrentState != null) CurrentState.PhysicsUpdate();
    }

    public void ChangeState(PlayerState newState)
    {
        if (CurrentState != null) CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }

    public void AttackAnimationFinished()
    {
        if (CurrentState != null) CurrentState.AttackAnimationFinished();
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

    private void CheckForWalls()
    {
        if (wallCheck != null)
        {
            IsTouchingWall = Physics2D.OverlapCircle(wallCheck.position, wallCheckRadius, groundLayer);
        }
    }

    public void ApplyVariableGravity()
    {
        if (rb.linearVelocity.y < -0.1f) rb.gravityScale = fallGravity;
        else if (rb.linearVelocity.y > 0.1f) rb.gravityScale = jumpGravity;
        else rb.gravityScale = normalGravity;
    }

    public void Flip()
    {
        if(CurrentState == damagedState || CurrentState == deathState) return; // Jangan flip saat terluka atau mati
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
    
    public void OnJump(InputValue value) 
    { 
        JumpPressed = value.isPressed; 
        JumpReleased = !value.isPressed; 
    }
    
    public void OnRun(InputValue value) { RunPressed = value.isPressed; }
    public void OnRoll(InputValue value) { RollPressed = value.isPressed; }
    public void OnAttack(InputValue value) { AttackPressed = value.isPressed; }
    public void OnSpellcast(InputValue value) { SpellcastPressed = value.isPressed; } 
    public void OnLeftShoulder(InputValue value) { if (value.isPressed) magic.PreviousSpell(); }
    public void OnRightShoulder(InputValue value) { if (value.isPressed) magic.NextSpell(); }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null) { Gizmos.color = Color.red; Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius); }
        if (headCheck != null) { Gizmos.color = Color.blue; Gizmos.DrawWireSphere(headCheck.position, headCheckRadius); }
        if (wallCheck != null) { Gizmos.color = Color.green; Gizmos.DrawWireSphere(wallCheck.position, wallCheckRadius); }
    }
}