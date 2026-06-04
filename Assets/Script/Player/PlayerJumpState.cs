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
        // 1. CEK WALL JUMP
        if (player.JumpPressed && player.IsTouchingWall)
        {
            player.ChangeState(player.WallJumpState);
            return; 
        }

        // 2. CEK MENDARAT
        if (player.isGrounded && player.rb.linearVelocity.y <= 0.1f)
        {
            player.ChangeState(player.IdleState);
            return;
        }

        // Cek aksi lain di udara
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
        // 1. Izinkan karakter bergerak secara horizontal di udara
        player.rb.linearVelocity = new Vector2(player.MoveInput.x * player.walkSpeed, player.rb.linearVelocity.y);

        // ========================================================
        // 2. PERBAIKAN FLIP: Panggil fungsi Flip agar karakter 
        //    bisa menengok ke kiri/kanan saat berada di udara!
        // ========================================================
        player.Flip();

        // 3. Fitur Short Jump
        if (player.JumpReleased && player.rb.linearVelocity.y > 0)
        {
            player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, player.rb.linearVelocity.y * player.jumpCutMultiplier);
            player.JumpReleased = false; 
        }
    }
}