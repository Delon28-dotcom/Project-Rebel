using UnityEngine;

public class PlayerWallJumpState : PlayerState
{
    private float timer;

    public PlayerWallJumpState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        base.Enter(); 
        
        player.anim.Play("Jump");
        player.PlaySound(player.wallJumpSound);

        // 1. Balik arah hadap player menjauhi dinding
        player.facingDirection = -player.facingDirection;
        player.transform.localScale = new Vector3(player.facingDirection, 1, 1);

        // 2. Berikan gaya dorong horizontal (menjauh) dan vertikal (ke atas)
        player.rb.linearVelocity = new Vector2(player.facingDirection * player.wallJumpHorizontalForce, player.wallJumpUpForce);

        timer = player.wallJumpDuration;
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;

        // Setelah durasi lockout selesai, kembalikan kontrol horizontal ke pemain di JumpState
        if (timer <= 0)
        {
            player.ChangeState(player.JumpState); 
        }
    }

    public override void PhysicsUpdate()
    {
        // Kunci kecepatan horizontal selama durasi peluncuran agar dorongannya stabil
        player.rb.linearVelocity = new Vector2(player.facingDirection * player.wallJumpHorizontalForce, player.rb.linearVelocity.y);
    }
}