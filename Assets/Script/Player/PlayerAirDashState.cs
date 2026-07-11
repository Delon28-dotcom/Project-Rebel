using UnityEngine;

public class PlayerAirDashState : PlayerState
{
    private float timer;

    public PlayerAirDashState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        player.RollPressed = false; // Konsumsi input dash/roll
        player.hasAirDashed = true; // Kunci batas 1 kali dash per lompatan

        // Mainkan animasi dash/roll dan suara
        player.anim.Play("Dash");
        player.PlaySound(player.rollSound);

        // Matikan gravitasi sepenuhnya agar meluncur lurus mendatar
        player.rb.gravityScale = 0f;
        player.rb.linearVelocity = new Vector2(player.airDashSpeed * player.facingDirection, 0f);

        timer = player.airDashDuration;
    }

    public override void Exit()
    {
        base.Exit();
        // Kembalikan gravitasi normal
        player.rb.gravityScale = player.normalGravity;
        
        // Sisakan sedikit momentum meluncur maju agar gerakan mengalir lancar
        player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x * 0.3f, 0f);
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;

        // 1. Dash selesai berdasarkan durasi timer
        if (timer <= 0)
        {
            player.ChangeState(player.FallState);
            return;
        }

        // 2. Jika menabrak dinding selama Air Dash, langsung menempel/slide
        if (player.IsTouchingWall)
        {
            player.ChangeState(player.WallSlideState);
            return;
        }
    }

    public override void PhysicsUpdate()
    {
        // Kunci kecepatan horizontal secara paksa agar meluncur lurus dan tidak terpengaruh gesekan luar
        player.rb.linearVelocity = new Vector2(player.airDashSpeed * player.facingDirection, 0f);
    }
}
