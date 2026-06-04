using UnityEngine;

public class PlayerWallJumpState : PlayerState
{
    private float horizontalJumpPercent = 0.5f; 
    
    // ==========================================
    // FITUR BARU: Waktu Pengunci Input (Input Lockout)
    // ==========================================
    private float inputLockTime = 0.15f; // Berapa lama (detik) input diabaikan setelah melompat
    private float lockTimer;

    public PlayerWallJumpState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        player.anim.SetBool("IsWallJumping", true);
        player.rb.linearVelocity = Vector2.zero;

        int wallDirection = player.facingDirection;

        // Auto-flip menjauh dari dinding
        player.facingDirection = -wallDirection; 
        player.transform.localScale = new Vector3(player.facingDirection, 1, 1); 

        // Lontarkan karakter
        float jumpDirectionX = -wallDirection * horizontalJumpPercent;
        player.rb.linearVelocity = new Vector2(jumpDirectionX, 1f) * player.jumpForce;

        player.JumpPressed = false;
        player.JumpReleased = false;

        // Mulai hitung mundur pengunci input!
        lockTimer = inputLockTime;
    }

    public override void LogicUpdate()
    {
        if (player.JumpPressed && player.IsTouchingWall)
        {
            player.ChangeState(player.WallJumpState);
            return;
        }
        
        if (player.isGrounded && player.rb.linearVelocity.y <= 0.1f)
        {
            player.ChangeState(player.IdleState);
            return;
        }

        if (player.rb.linearVelocity.y <= 0)
        {
            player.ChangeState(player.JumpState);
            return;
        }
    }

    public override void PhysicsUpdate()
    {
        // Kurangi timer setiap frame
        lockTimer -= Time.deltaTime;

        // ========================================================
        // HANYA izinkan Flip dan Air Steering JIKA timer sudah habis!
        // ========================================================
        if (lockTimer <= 0)
        {
            player.Flip(); // Putar badan

            // Air steering (Belok di udara)
            if (Mathf.Abs(player.MoveInput.x) > 0.1f)
            {
                float targetVelocityX = player.MoveInput.x * player.walkSpeed;
                player.rb.linearVelocity = new Vector2(Mathf.Lerp(player.rb.linearVelocity.x, targetVelocityX, Time.deltaTime * 10f), player.rb.linearVelocity.y);
            }
        }

        // Fitur Short Jump
        if (player.JumpReleased && player.rb.linearVelocity.y > 0)
        {
            player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, player.rb.linearVelocity.y * player.jumpCutMultiplier);
            player.JumpReleased = false;
        }
    }

    public override void Exit()
    {
        player.anim.SetBool("IsWallJumping", false);
    }
}