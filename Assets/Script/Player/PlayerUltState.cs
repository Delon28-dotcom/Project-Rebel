using UnityEngine;

public class PlayerUltState : PlayerState
{
    private float ultDuration = 1.2f; // Sesuaikan dengan panjang animasi Ultimate Anda
    private float timer;

    public PlayerUltState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        player.UltPressed = false;
        player.anim.Play("Ult");
        player.PlaySound(player.ultSound);

        // Hentikan karakter total saat mengeluarkan jurus ulti
        player.rb.linearVelocity = Vector2.zero;

        // Reset flag damage swing & picu damage programmatik (fallback jika animation event absen)
        if (player.combat != null)
        {
            player.combat.hasDealtDamageThisSwing = false;
            player.combat.AttackUlt();
        }

        timer = ultDuration;
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            player.ChangeState(player.IdleState);
        }
    }
}
