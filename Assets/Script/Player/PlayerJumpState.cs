using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        player.anim.Play("Jump");

        if (player.isGrounded)
        {
            player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, player.jumpForce);
            player.JumpPressed = false; 
        }
    }

    public override void LogicUpdate()
    {
        // ========================================================
        // 1. TRANSISI KE WALL SLIDE (Fitur Baru Ep 21)
        // Syarat: Di udara + Nempel dinding + Gerakan jatuh (Y < 0) + Tekan arah ke dinding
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
            player.ChangeState(player.AttackState);
        }
        else if (player.SpellcastPressed)
        {
            player.ChangeState(player.SpellcastState);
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