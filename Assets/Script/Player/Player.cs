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

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip walkSound;
    public AudioClip runSound;
    public float walkStepInterval = 0.35f;
    public float runStepInterval = 0.28f;
    public AudioClip jumpSound;
    public AudioClip wallJumpSound;
    public AudioClip rollSound;
    public AudioClip attack1Sound;
    public AudioClip attack2Sound;
    public AudioClip attack3Sound;
    public AudioClip attackGB1Sound;
    public AudioClip attackGB2Sound;
    public AudioClip attackGB3Sound;
    public AudioClip jumpAttackSound;
    public AudioClip hurtSound;
    public AudioClip deathSound;
    public AudioClip spellcastSound;
    public AudioClip ultSound;
    public AudioClip climbSound;

    [Header("Attack Animation Speed Settings")]
    public float attack1AnimSpeed = 1f;
    public float attack2AnimSpeed = 1f;
    public float attack3AnimSpeed = 1f;
    public float attackGB1AnimSpeed = 1f;
    public float attackGB2AnimSpeed = 1f;
    public float attackGB3AnimSpeed = 1f;

    [Header("Movement Variables")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 15f;
    public float jumpCutMultiplier = 0.5f;

    [Header("Wall Jump Settings")] // TAMBAHAN BARU
    public float wallJumpUpForce = 15f; // Angka ini muncul di Inspector
    public float wallJumpHorizontalForce = 8f;
    public float wallJumpDuration = 0.15f;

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

    [Header("Wall Slide & Climb Settings")]
    public float wallSlideSpeed = -2f;
    public float wallSlideVisualOffset = 0.65f;
    public float climbSpeed = 3f;
    public float climbVisualOffset = 0.45f;

    [Header("Ledge Climb Offsets (AlexDev)")]
    public Vector2 ledgeClimbOffset1 = new Vector2(0.3f, 1.8f);
    public Vector2 ledgeClimbOffset2 = new Vector2(0.5f, 1.3f);
    public float ledgeCheckDistance = 1.0f;
    public float ledgeCheckHeightBuffer = 1.5f; // Tinggi buffer agar raycast vertikal mulai di atas platform
    public float ledgeHangDuration = 0.15f; // Jeda gantung sebelum memanjat otomatis
    public float ledgeClimbDuration = 0.8f;  // Durasi animasi memanjat
    
    [Header("Ledge Climb Visual Offsets")]
    public Vector2 ledgeHangVisualOffset = new Vector2(0f, 0f);
    public Vector2 ledgeHangIdleVisualOffset = new Vector2(0f, 0f); // Offset visual khusus untuk Hang Idle
    public Vector2 ledgeClimbVisualOffset = new Vector2(0f, 0f);

    [Header("Air Dash Settings")]
    public float airDashSpeed = 15f;
    public float airDashDuration = 0.2f;
    public bool hasAirDashed { get; set; }
    public bool isKnockbackDisabled { get; set; }

    public Vector2 LedgeHangPos { get; set; }
    public Vector2 LedgeClimbPos { get; set; }

    // --- FSM STATES ---
    public PlayerState CurrentState { get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerFallState FallState { get; private set; }
    public PlayerRollState RollState { get; private set; }
    public PlayerAttackState AttackState { get; private set; } 
    public PlayerSpellcastState SpellcastState { get; private set; } 
    public PlayerWallJumpState WallJumpState { get; private set; }
    public PlayerWallSlideState WallSlideState { get; private set; }
    public PlayerCrouchState CrouchState { get; private set; }
    public PlayerLedgeHangState LedgeHangState { get; private set; }
    public PlayerLedgeClimbState LedgeClimbState { get; private set; }
    public PlayerGBAttackState GBAttackState { get; private set; }
    public PlayerJumpAttackState JumpAttackState { get; private set; }
    public PlayerGBJumpAttackState GBJumpAttackState { get; private set; }
    public PlayerUltState UltState { get; private set; }
    public PlayerClimbState ClimbState { get; private set; }
    public PlayerAirDashState AirDashState { get; private set; }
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
    public bool GBPressed { get; set; }
    public bool UltPressed { get; set; }
    public bool CrouchPressed { get; set; }
    
    public int facingDirection = 1;
    public float InitialSpriteLocalY { get; private set; }
    private float normalHeight;
    private Vector2 normalOffset;

    void Awake()
    {
        // KOREKSI MUTLAK: Mengambil referensi Damage dari objek anak tempat Sprite berada.
        // Jika tidak ada ini, PlayerDamagedState akan error NullReference!
        damage = GetComponentInChildren<Damage>();
        
        // Pastikan variabel komponen inti lain juga tidak kosong
        if (anim == null) anim = GetComponentInChildren<Animator>();
        if (anim != null) InitialSpriteLocalY = anim.transform.localPosition.y;
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        // Inisialisasi States
        IdleState = new PlayerIdleState(this);
        MoveState = new PlayerMoveState(this);
        JumpState = new PlayerJumpState(this);
        FallState = new PlayerFallState(this);
        RollState = new PlayerRollState(this);
        AttackState = new PlayerAttackState(this); 
        SpellcastState = new PlayerSpellcastState(this); 
        WallJumpState = new PlayerWallJumpState(this); 
        WallSlideState = new PlayerWallSlideState(this);
        CrouchState = new PlayerCrouchState(this);
        LedgeHangState = new PlayerLedgeHangState(this);
        LedgeClimbState = new PlayerLedgeClimbState(this);
        GBAttackState = new PlayerGBAttackState(this);
        JumpAttackState = new PlayerJumpAttackState(this);
        GBJumpAttackState = new PlayerGBJumpAttackState(this);
        UltState = new PlayerUltState(this);
        ClimbState = new PlayerClimbState(this);
        AirDashState = new PlayerAirDashState(this);
        damagedState = new PlayerDamagedState(this);
        deathState = new PlayerDeathState(this);
        ServiceLocator.Register(this);
    }

    void OnDestroy()
    {
        ServiceLocator.Unregister<Player>();
    }

    void Start()
    {
        if (rb != null) rb.gravityScale = normalGravity;
        if (playerCollider != null)
        {
            normalHeight = playerCollider.size.y;
            normalOffset = playerCollider.offset;

            // Koreksi otomatis posisi GroundCheck agar tepat di batas bawah collider kaki
            if (groundCheck != null)
            {
                groundCheck.localPosition = new Vector3(groundCheck.localPosition.x, normalOffset.y - (normalHeight / 2f), 0f);
            }
        }
        ChangeState(IdleState);
    }

    void Update()
    {
        if (anim == null || playerCollider == null || headCheck == null) return;
        
        // Hentikan proses logika dan animasi jika game sedang dipause
        if (Time.timeScale == 0f)
        {
            // Bersihkan input tombol aksi agar tidak menumpuk saat di-unpause
            JumpPressed = false;
            AttackPressed = false;
            SpellcastPressed = false;
            RollPressed = false;
            GBPressed = false;
            UltPressed = false;
            return;
        }
        
        // BYPASS: PAKSA WALL JUMP DARI STATE MANAPUN (Kecuali Ledge Hang & Climb)
        if (JumpPressed && IsTouchingWall && !isGrounded && CurrentState != LedgeHangState && CurrentState != LedgeClimbState)
        {
            ChangeState(WallJumpState);
            JumpPressed = false; 
            return; 
        }

        if (CurrentState != null) CurrentState.LogicUpdate();
        HandleAnimations();
    }

    private void LateUpdate()
    {
        if (anim == null) return;

        // JANGAN KUNCI posisi jika sedang bergantung atau memanjat ledge, agar visual offset animasi panjat berfungsi!
        if (CurrentState == LedgeHangState || CurrentState == LedgeClimbState) return;

        // Kunci posisi Y sprite lokal agar selalu mengikuti offset manual yang Anda atur di Editor (mencegah drift)
        anim.transform.localPosition = new Vector3(anim.transform.localPosition.x, InitialSpriteLocalY, 0f);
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
        if (groundCheck != null)
        {
            groundCheck.localPosition = new Vector3(groundCheck.localPosition.x, normalOffset.y - (normalHeight / 2f), 0f);
        }
    }

    public void SetColliderSlide()
    {
        float bottomEdge = normalOffset.y - (normalHeight / 2f);
        Vector2 calculatedSlideOffset = new Vector2(normalOffset.x, bottomEdge + (slideHeight / 2f) + rollVisualCorrection);
        playerCollider.size = new Vector2(playerCollider.size.x, slideHeight);
        playerCollider.offset = calculatedSlideOffset;
        if (groundCheck != null)
        {
            groundCheck.localPosition = new Vector3(groundCheck.localPosition.x, calculatedSlideOffset.y - (slideHeight / 2f), 0f);
        }
    }

    public void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded)
        {
            hasAirDashed = false;
        }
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
        // Jangan ubah/terapkan gravitasi jika sedang menggantung, memanjat, meluncur, atau menempel dinding
        if (CurrentState == LedgeHangState || CurrentState == LedgeClimbState || CurrentState == ClimbState || CurrentState == WallSlideState)
        {
            return;
        }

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

    // --- AUDIO SYSTEM METHODS ---
    public void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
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
    public void OnGuardBreak(InputValue value) { GBPressed = value.isPressed; }
    public void OnUlt(InputValue value) { UltPressed = value.isPressed; }
    public void OnCrouch(InputValue value) { CrouchPressed = value.isPressed; }
    public void OnLeftShoulder(InputValue value) { if (value.isPressed) magic.PreviousSpell(); }
    public void OnRightShoulder(InputValue value) { if (value.isPressed) magic.NextSpell(); }

    public bool CheckForLedge(out Vector2 hangPos, out Vector2 climbPos)
    {
        hangPos = Vector2.zero;
        climbPos = Vector2.zero;

        // 1. Raycast horizontal ke depan mencari dinding
        Vector2 dir = new Vector2(facingDirection, 0f);
        RaycastHit2D wallHit = Physics2D.Raycast(wallCheck.position, dir, ledgeCheckDistance, groundLayer);

        if (wallHit)
        {
            // Gunakan koordinat X titik tabrakan secara langsung (lebih akurat)
            float wallX = wallHit.point.x;
            
            // Raycast vertikal dimulai dari atas kepala (ditambah buffer tinggi agar tidak mulai di dalam collider platform)
            Vector2 verticalRayStart = new Vector2(wallX + (0.05f * facingDirection), headCheck.position.y + ledgeCheckHeightBuffer);
            float rayLength = ledgeCheckHeightBuffer + (headCheck.position.y - wallCheck.position.y) + 1f;
            RaycastHit2D ledgeHit = Physics2D.Raycast(verticalRayStart, Vector2.down, rayLength, groundLayer);

            if (ledgeHit)
            {
                // FILTER 1: Normal permukaan HARUS menghadap ke atas (y > 0)
                // Ini mencegah player menempel pada sisi bawah platform (ceiling/plafon)
                if (ledgeHit.normal.y < 0.5f)
                {
                    return false;
                }

                // FILTER 2: Tepi yang terdeteksi harus berada DI ATAS posisi kepala player
                // Ini mencegah player menempel pada tepi yang ada di bawahnya (tile ground biasa)
                if (ledgeHit.point.y < headCheck.position.y)
                {
                    return false;
                }

                // Sudut platform yang presisi
                Vector2 ledgeCorner = new Vector2(wallX, ledgeHit.point.y);

                // Posisi Snap 1 (Gantung fisik Rigidbody)
                hangPos = new Vector2(ledgeCorner.x - (facingDirection * ledgeClimbOffset1.x), ledgeCorner.y - ledgeClimbOffset1.y);

                // Posisi Snap 2 (Pendaratan fisik Rigidbody)
                climbPos = new Vector2(ledgeCorner.x + (facingDirection * ledgeClimbOffset2.x), ledgeCorner.y + ledgeClimbOffset2.y);
                
                return true;
            }
        }
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null) { Gizmos.color = Color.red; Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius); }
        if (headCheck != null) { Gizmos.color = Color.blue; Gizmos.DrawWireSphere(headCheck.position, headCheckRadius); }
        if (wallCheck != null) { Gizmos.color = Color.green; Gizmos.DrawWireSphere(wallCheck.position, wallCheckRadius); }
    }
}