using UnityEngine;

public class PlayerGBAttackState : PlayerState
{
    private float safeTimer;
    private int comboStep;
    private bool comboRequested;

    public PlayerGBAttackState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        comboStep = 1;
        comboRequested = false;
        player.GBPressed = false; 

        player.rb.linearVelocity = new Vector2(0, player.rb.linearVelocity.y);
        
        // Mainkan Heavy Attack / Guard Break 1 secara langsung dengan pengaturan kecepatan
        player.anim.speed = player.attackGB1AnimSpeed;
        player.anim.Play("Attack GB 1");
        player.PlaySound(player.attackGB1Sound);

        // Reset flag damage swing & picu damage programmatik (fallback jika animation event absen)
        if (player.combat != null)
        {
            player.combat.hasDealtDamageThisSwing = false;
            player.combat.AttackGB(1);
        }
        
        safeTimer = 0.8f; // Failsafe timer
    }

    public override void Exit()
    {
        base.Exit();
        comboStep = 1;
        comboRequested = false;
        
        // Kembalikan kecepatan animasi ke normal
        player.anim.speed = 1f;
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

        // Deteksi klik tombol Guard Break lanjutan untuk combo berikutnya
        if (player.GBPressed)
        {
            comboRequested = true;
            player.GBPressed = false; // Konsumsi input
        }

        safeTimer -= Time.deltaTime;
        if (safeTimer <= 0)
        {
            AttackAnimationFinished();
        }
    }

    public override void AttackAnimationFinished()
    {
        if (comboRequested && comboStep < 3)
        {
            comboStep++;
            comboRequested = false;
            safeTimer = 0.8f;

            // Reset flag damage swing
            if (player.combat != null)
            {
                player.combat.hasDealtDamageThisSwing = false;
            }

            if (comboStep == 2)
            {
                player.anim.speed = player.attackGB2AnimSpeed;
                player.anim.Play("Attack GB 2");
                player.PlaySound(player.attackGB2Sound);
                if (player.combat != null) player.combat.AttackGB(2);
            }
            else if (comboStep == 3)
            {
                player.anim.speed = player.attackGB3AnimSpeed;
                player.anim.Play("Attack GB 3");
                player.PlaySound(player.attackGB3Sound);
                if (player.combat != null) player.combat.AttackGB(3);
            }
            return;
        }

        // Jika combo selesai, kembali ke Idle/Move
        if (Mathf.Abs(player.MoveInput.x) > 0.1f)
            player.ChangeState(player.MoveState);
        else
            player.ChangeState(player.IdleState);
    }
}
