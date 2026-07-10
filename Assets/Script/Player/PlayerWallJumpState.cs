using UnityEngine;

public class PlayerWallJumpState : PlayerState
{
    public PlayerWallJumpState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        base.Enter(); 
        
        player.anim.Play("Jump");
        player.PlaySound(player.wallJumpSound);

        player.rb.linearVelocity = new Vector2(0f, player.wallJumpUpForce);
    }

    public override void LogicUpdate()
    {
        // Segera setelah gaya fisika ke atas tereksekusi, 
        // lemparkan kembali ke JumpState (status mengudara biasa)
        // Ini memastikan pemain bisa langsung menekan arah dinding lagi untuk kembali menempel
        player.ChangeState(player.JumpState); 
    }
}