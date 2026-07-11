using UnityEngine;

public class PlayerFallState : PlayerState
{
    public PlayerFallState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        player.anim.Play("Fall");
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

        // 1. Transisi ke Wall Slide atau Climb jika menempel dinding saat jatuh
        if (player.IsTouchingWall)
        {
            bool isPressingWall = Mathf.Abs(player.MoveInput.x) > 0.1f && Mathf.Sign(player.MoveInput.x) == player.facingDirection;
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

        // 2. Jika mendarat di tanah
        if (player.isGrounded && player.rb.linearVelocity.y <= 0.1f)
        {
            player.ChangeState(player.IdleState);
            return;
        }

        // 3. Serangan Udara (Jump Attack / Gunblade Attack)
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

        // 4. CEK AIR DASH
        if (player.RollPressed && !player.hasAirDashed)
        {
            player.ChangeState(player.AirDashState);
            return;
        }
    }

    public override void PhysicsUpdate()
    {
        // Mempertahankan kontrol horizontal di udara
        player.rb.linearVelocity = new Vector2(player.MoveInput.x * player.walkSpeed, player.rb.linearVelocity.y);
        player.Flip();
    }
}
