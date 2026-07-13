using UnityEngine;

public class PlayerSpellcastState : PlayerState
{
    private float safeTimer;

    public PlayerSpellcastState(Player player) : base(player) { }

    public override void Enter()
    {
        player.SpellcastPressed = false; // Konsumsi input

        // Hentikan karakter saat merapal mantra
        player.rb.linearVelocity = new Vector2(0, player.rb.linearVelocity.y);
        
        // Pemicu animasi Casting langsung
        player.anim.Play("Heal");
        player.PlaySound(player.spellcastSound);

        // Eksekusi mantra teleport (bisa juga dipindah ke Animation Event jika mau)
        player.magic.CastSpell();

        safeTimer = 1f; // Failsafe timer (berjaga-jaga jika Animation Event nyangkut)
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void LogicUpdate()
    {
        // Mekanik Animation Cancel: Dash/Roll membatalkan casting sihir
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
        
        // Memaksa keluar dari state jika melebihi batas waktu (failsafe)
        if (safeTimer <= 0)
        {
            AttackAnimationFinished();
        }
    }

    // Fungsi override untuk menerima sinyal bahwa animasi selesai
    public override void AttackAnimationFinished()
    {
        if (Mathf.Abs(player.MoveInput.x) > 0.1f)
        {
            player.ChangeState(player.MoveState);
        }
        else
        {
            player.ChangeState(player.IdleState);
        }
    }
}