using UnityEngine;

public class PlayerMoveState : PlayerState
{
    public PlayerMoveState(Player player) : base(player) { }

    public override void Enter()
    {
        player.anim.SetInteger("AnimState", 1);

        // --- KODE BARU: MENGHAPUS MEMORI INPUT HANTU ---
        player.anim.ResetTrigger("Jump");
        player.anim.ResetTrigger("Roll");
        player.JumpPressed = false;
        player.RollPressed = false;
        // -----------------------------------------------
    }

    public override void LogicUpdate()
    {
        player.Flip();

        if (player.RollPressed && player.isGrounded)
        {
            player.ChangeState(player.RollState);
        }
        else if (player.JumpPressed && player.isGrounded)
        {
            player.ChangeState(player.JumpState);
        }
        else if (Mathf.Abs(player.MoveInput.x) <= 0.1f)
        {
            player.ChangeState(player.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        float currentSpeed = player.RunPressed ? player.runSpeed : player.walkSpeed;
        float targetSpeed = player.MoveInput.x * currentSpeed;
        player.rb.linearVelocity = new Vector2(targetSpeed, player.rb.linearVelocity.y);
    }
}