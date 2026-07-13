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

    private bool isGameOverStarted = false;

    public override void Enter()
    {
        base.Enter();
        
        // 1. Pemicu utama agar Animator pindah ke klip kematian langsung
        player.anim.Play("Death");
        player.PlaySound(player.deathSound);

        // Mulai zoom kamera sinematik
        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.StartCameraZoom();
        }

        // 2. Terapkan fisika pentalan
        knockbackDuration = damage.knockbackDuration;
        rb.linearVelocity = new Vector2(knockbackVelocity, rb.linearVelocity.y);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        // Cek jika animasi death sudah mencapai frame terakhir (sekitar >95%)
        if (!isGameOverStarted && player.anim.GetCurrentAnimatorStateInfo(0).IsName("Death") && 
            player.anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.95f)
        {
            // Hentikan kecepatan animasi agar tidak looping
            player.anim.speed = 0f;
            
            isGameOverStarted = true;
            
            // Panggil GameOverManager untuk layar merah dan teks
            if (GameOverManager.Instance != null)
            {
                GameOverManager.Instance.StartRedScreenSequence(player);
            }
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        // Selama waktu pentalan belum habis, kurangi waktunya
        if (knockbackDuration > 0)
        {
            knockbackDuration -= Time.fixedDeltaTime;
            
            if (knockbackDuration <= 0)
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
        // Kembalikan speed normal jika resurrect / pindah state
        player.anim.speed = 1f;
        isGameOverStarted = false;
    }
}