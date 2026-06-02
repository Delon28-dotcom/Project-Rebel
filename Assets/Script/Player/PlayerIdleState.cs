using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player player) : base(player) { }

    public override void Enter()
    {
        player.rb.linearVelocity = new Vector2(0, player.rb.linearVelocity.y);
        player.anim.SetInteger("AnimState", 0); 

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
        else if (Mathf.Abs(player.MoveInput.x) > 0.1f)
        {
            player.ChangeState(player.MoveState);
        }
    }
}