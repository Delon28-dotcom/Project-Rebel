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
        Vector2 headWallCheckPos = new Vector2(player.wallCheck.position.x, player.headCheck.position.y);
        bool isLedgeDetected = player.IsTouchingWall && 
                               !Physics2D.OverlapCircle(headWallCheckPos, player.wallCheckRadius, player.groundLayer);
        
        if (isLedgeDetected && player.rb.linearVelocity.y < 0.1f)
        {
            player.ChangeState(player.LedgeHangState);
            return;
        }
        */

        // 1. Transisi ke Wall Slide jika menempel dinding saat jatuh
        if (player.IsTouchingWall && Mathf.Abs(player.MoveInput.x) > 0.1f && Mathf.Sign(player.MoveInput.x) == player.facingDirection)
        {
            player.ChangeState(player.WallSlideState);
            return;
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
    }

    public override void PhysicsUpdate()
    {
        // Mempertahankan kontrol horizontal di udara
        player.rb.linearVelocity = new Vector2(player.MoveInput.x * player.walkSpeed, player.rb.linearVelocity.y);
        player.Flip();
    }
}
