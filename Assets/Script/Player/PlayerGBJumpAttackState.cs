using UnityEngine;

public class PlayerGBJumpAttackState : PlayerState
{
    private float safeTimer;

    public PlayerGBJumpAttackState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        player.GBPressed = false;
        player.anim.Play("Attack gb"); // Memainkan animasi Gunblade udara (case-sensitive)
        player.PlaySound(player.attackGB1Sound);

        // Reset flag damage swing & picu damage programmatik (fallback jika animation event absen)
        if (player.combat != null)
        {
            player.combat.hasDealtDamageThisSwing = false;
            player.combat.AttackGB(1);
        }
        
        safeTimer = 0.5f; // Durasi total tebasan Gunblade udara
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

        // Jika waktu selesai atau menyentuh tanah
        if (safeTimer <= 0 || player.isGrounded)
        {
            AttackAnimationFinished();
        }
    }

    public override void PhysicsUpdate()
    {
        // Kontrol udara horizontal terbatas saat menyerang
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
