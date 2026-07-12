using UnityEngine;

public class PlayerDeathState : PlayerState
{
    private float knockbackVelocity;
    private float knockbackDuration;

    public PlayerDeathState(Player player) : base(player) { }

    public void SetParameters(int knockbackDirection)
    {
        // Menghitung kekuatan dan arah pentalan terakhir
        if (player.isKnockbackDisabled)
        {
            knockbackVelocity = 0f;
            player.isKnockbackDisabled = false; // Reset pengaman
        }
        else
        {
            knockbackVelocity = knockbackDirection * damage.knockbackForce;
        }
    }

    public override void Enter()
    {
        base.Enter();
        
        // 1. Pemicu utama agar Animator pindah ke klip kematian langsung
        player.anim.Play("Death");
        player.PlaySound(player.deathSound);

        // 2. Terapkan fisika pentalan
        knockbackDuration = damage.knockbackDuration;
        rb.linearVelocity = new Vector2(knockbackVelocity, rb.linearVelocity.y);
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        // Selama waktu pentalan belum habis, kurangi waktunya
        if (knockbackDuration > 0)
        {
            knockbackDuration -= Time.fixedDeltaTime;
            
            // Tepat saat waktu habis, rem karakter secara horizontal
            if (knockbackDuration <= 0)
            {
                // Rem kecepatan sumbu X agar mayat tidak terus meluncur menembus tembok,
                // tapi biarkan sumbu Y agar gravitasi tetap menarik mayat ke lantai.
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                
                // PERHATIAN: 
                // State sengaja dibiarkan "menggantung" di sini. 
                // Tidak ada player.ChangeState(), sehingga karakter terkunci dalam status mati.
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}