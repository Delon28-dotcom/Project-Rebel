using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        player.anim.Play("Jump");
        player.PlaySound(player.jumpSound);

        if (player.isGrounded)
        {
            player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, player.jumpForce);
            player.JumpPressed = false; 
        }
    }

    public override void LogicUpdate()
    {
        /* NONAKTIFKAN SEMENTARA: DETEKSI LEDGE HANG
        // 0. DETEKSI LEDGE HANG (Referensi AlexDev)
        if (player.rb.linearVelocity.y < 0.1f)
        {
            Vector2 hangPos, climbPos;
            if (player.CheckForLedge(out hangPos, out climbPos))
            {
                player.LedgeHangPos = hangPos;
                player.LedgeClimbPos = climbPos;
                player.ChangeState(player.LedgeHangState);
                return;
            }
        }
        */

        // 1. TRANSISI KE WALL SLIDE ATAU CLIMB
        // Syarat: Di udara + Nempel dinding + Gerakan jatuh (Y < 0)
        // ========================================================
        if (!player.isGrounded && player.IsTouchingWall && player.rb.linearVelocity.y < -0.1f)
        {
            bool isPressingWall = Mathf.Sign(player.MoveInput.x) == player.facingDirection && Mathf.Abs(player.MoveInput.x) > 0.1f;
            bool isPressingClimb = Mathf.Abs(player.MoveInput.y) > 0.1f;

            if (isPressingClimb)
            {
                player.ChangeState(player.ClimbState);
                return;
            }
            else if (isPressingWall)
            {
                player.ChangeState(player.WallSlideState);
                return;
            }
        }

        // 2. CEK WALL JUMP LOMPATAN ULANG
        if (player.JumpPressed && player.IsTouchingWall)
        {
            player.ChangeState(player.WallJumpState);
            return; 
        }

        // 3. CEK MENDARAT
        if (player.isGrounded && player.rb.linearVelocity.y <= 0.1f)
        {
            player.ChangeState(player.IdleState);
            return;
        }

        // Cek aksi serangan/sihir di udara
        if (player.AttackPressed)
        {
            player.ChangeState(player.JumpAttackState);
            return;
        }
        else if (player.GBPressed)
        {
            player.ChangeState(player.GBJumpAttackState);
            return;
        }
        else if (player.SpellcastPressed)
        {
            player.ChangeState(player.SpellcastState);
            return;
        }

        // 4. CEK AIR DASH
        if (player.RollPressed && !player.hasAirDashed)
        {
            player.ChangeState(player.AirDashState);
            return;
        }
    }

    public override void PhysicsUpdate()
    {
        // Izinkan kontrol pergerakan horizontal dan berbalik arah di udara
        player.rb.linearVelocity = new Vector2(player.MoveInput.x * player.walkSpeed, player.rb.linearVelocity.y);
        player.Flip();

        // Fitur Short Jump
        if (player.JumpReleased && player.rb.linearVelocity.y > 0)
        {
            player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, player.rb.linearVelocity.y * player.jumpCutMultiplier);
            player.JumpReleased = false; 
        }
    }
}