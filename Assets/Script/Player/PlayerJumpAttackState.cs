using UnityEngine;

public class PlayerJumpAttackState : PlayerState
{
    private float safeTimer;

    public PlayerJumpAttackState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        player.AttackPressed = false;
        player.anim.Play("Jump Attack");
        player.PlaySound(player.jumpAttackSound);

        // Reset flag damage swing & picu damage programmatik (fallback jika animation event absen)
        if (player.combat != null)
        {
            player.combat.hasDealtDamageThisSwing = false;
            player.combat.Attack();
        }
        
        safeTimer = 0.5f; // Durasi total tebasan udara
    }

    public override void LogicUpdate()
    {
        // Mekanik Animation Cancel: Dash/Roll membatalkan serangan
        if (player.RollPressed)
        {
            if (player.isGrounded)
            {
                player.RollPressed = false; // Konsumsi input
                player.ChangeState(player.RollState);
                return;
            }
            else if (!player.hasAirDashed)
            {
                player.RollPressed = false; // Konsumsi input
                player.ChangeState(player.AirDashState);
                return;
            }
        }

        safeTimer -= Time.deltaTime;

        // Jika selesai menyerang atau mendarat di tanah
        if (safeTimer <= 0 || player.isGrounded)
        {
            AttackAnimationFinished();
        }
    }

    public override void PhysicsUpdate()
    {
        // Tetap izinkan sedikit kontrol udara (horizontal) saat menyerang
        player.rb.linearVelocity = new Vector2(player.MoveInput.x * player.walkSpeed, player.rb.linearVelocity.y);
        player.Flip();
    }

    public override void AttackAnimationFinished()
    {
        if (player.isGrounded)
        {
            player.ChangeState(player.IdleState);
        }
        else
        {
            player.ChangeState(player.FallState);
        }
    }
}
