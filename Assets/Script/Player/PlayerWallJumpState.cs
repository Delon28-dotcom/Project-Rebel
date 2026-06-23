using UnityEngine;

public class PlayerWallJumpState : PlayerState
{
    private float horizontalJumpPercent = 0.5f; 
    private float inputLockTime = 0.15f; 
    private float lockTimer;

    public PlayerWallJumpState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        player.anim.SetBool("IsWallJumping", true);
        player.rb.linearVelocity = Vector2.zero;

        int wallDirection = player.facingDirection;

        // Auto-flip awal menjauh dari dinding tempat memantul
        player.facingDirection = -wallDirection; 
        player.transform.localScale = new Vector3(player.facingDirection, 1, 1); 

        // Berikan gaya dorong pantulan
        float jumpDirectionX = -wallDirection * horizontalJumpPercent;
        player.rb.linearVelocity = new Vector2(jumpDirectionX, 1f) * player.jumpForce;

        player.JumpPressed = false;
        player.JumpReleased = false;

        // Kunci input sementara agar gerakan dorong mulus keluar dari dinding
        lockTimer = inputLockTime;
    }

    public override void LogicUpdate()
    {
        // ========================================================
        // 1. TRANSISI KE WALL SLIDE (Fitur Baru Ep 21)
        // Jika setelah memantul pemain malah berbalik menempel lagi ke dinding
        // ========================================================
        if (!player.isGrounded && 
            player.IsTouchingWall && 
            player.rb.linearVelocity.y < -0.1f && 
            Mathf.Sign(player.MoveInput.x) == player.facingDirection && 
            Mathf.Abs(player.MoveInput.x) > 0.1f)
        {
            player.ChangeState(player.WallSlideState);
            return;
        }

        // Cek jika melakukan berantai lompatan dinding berikutnya
        if (player.JumpPressed && player.IsTouchingWall)
        {
            player.ChangeState(player.WallJumpState);
            return;
        }
        
        // Cek jika mendarat di tanah
        if (player.isGrounded && player.rb.linearVelocity.y <= 0.1f)
        {
            player.ChangeState(player.IdleState);
            return;
        }

        // Jika dorongan atas habis dan mulai turun, kembalikan ke kontrol melayang biasa
        if (player.rb.linearVelocity.y <= 0)
        {
            player.ChangeState(player.JumpState);
            return;
        }
    }

    public override void PhysicsUpdate()
    {
        lockTimer -= Time.deltaTime;

        // Jika waktu penguncian input selesai, berikan kendali balik ke tangan pemain
        if (lockTimer <= 0)
        {
            player.Flip(); 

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