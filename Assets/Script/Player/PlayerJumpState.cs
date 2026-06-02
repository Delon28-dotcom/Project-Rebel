using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player player) : base(player) { }

    public override void Enter()
    {
        player.anim.SetTrigger("Jump");
        player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, player.jumpForce);
        player.JumpPressed = false; 
    }

    public override void LogicUpdate()
    {
        player.Flip();

        // Variasi Tinggi Lompatan (Jump Cut)
        if (player.JumpReleased && player.rb.linearVelocity.y > 0)
        {
            player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, player.rb.linearVelocity.y * player.jumpCutMultiplier);
            player.JumpReleased = false;
        }

        // Mendarat kembali ke Idle atau Move
        if (player.isGrounded && player.rb.linearVelocity.y <= 0)
        {
            if (Mathf.Abs(player.MoveInput.x) > 0.1f) player.ChangeState(player.MoveState);
            else player.ChangeState(player.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        // Pergerakan di udara
        float currentSpeed = player.RunPressed ? player.runSpeed : player.walkSpeed;
        float targetSpeed = player.MoveInput.x * currentSpeed;
        player.rb.linearVelocity = new Vector2(targetSpeed, player.rb.linearVelocity.y);
    }
}