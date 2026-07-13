using UnityEngine;

public class PlayerAttackState : PlayerState
{
    private float safeTimer;
    private int comboStep;
    private bool comboRequested;

    public PlayerAttackState(Player player) : base(player) { }

    public override void Enter()
    {
        // Reset memori combo saat pertama kali mulai menyerang
        comboStep = 1;
        comboRequested = false;
        player.AttackPressed = false; 

        player.rb.linearVelocity = new Vector2(0, player.rb.linearVelocity.y);
        
        // Pemicu Attack 1 secara langsung dengan pengaturan kecepatan
        player.anim.speed = player.attack1AnimSpeed;
        player.anim.Play("Attack 1");
        player.PlaySound(player.attack1Sound);
        
        // Reset flag damage swing & picu damage programmatik (fallback jika animation event absen)
        if (player.combat != null)
        {
            player.combat.hasDealtDamageThisSwing = false;
            player.combat.Attack();
        }
        
        safeTimer = 0.8f; 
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

        // Jika pemain klik serang LAGI saat animasi masih berjalan, catat permintaannya!
        if (player.AttackPressed)
        {
            comboRequested = true;
            player.AttackPressed = false; // Konsumsi input
        }

        safeTimer -= Time.deltaTime;
        
        // Failsafe darurat
        if (safeTimer <= 0)
        {
            AttackAnimationFinished();
        }
    }

    public override void AttackAnimationFinished()
    {
        // Jika pemain meminta combo, dan combonya belum mentok di pukulan ke-3
        if (comboRequested && comboStep < 3)
        {
            comboStep++; // Naikkan ke pukulan selanjutnya
            comboRequested = false; // Reset permintaan
            safeTimer = 0.8f; // Reset waktu darurat untuk animasi baru

            // Reset flag damage swing
            if (player.combat != null)
            {
                player.combat.hasDealtDamageThisSwing = false;
            }

            // Mainkan animasi dan suara sesuai urutan combo secara langsung dengan pengaturan kecepatan
            if (comboStep == 2)
            {
                player.anim.speed = player.attack2AnimSpeed;
                player.anim.Play("Attack 2");
                player.PlaySound(player.attack2Sound);
                if (player.combat != null) player.combat.Attack();
            }
            else if (comboStep == 3)
            {
                player.anim.speed = player.attack3AnimSpeed;
                player.anim.Play("Attack 3");
                player.PlaySound(player.attack3Sound);
                if (player.combat != null) player.combat.Attack();
            }
            
            return; // Hentikan kode di sini agar JANGAN keluar dari AttackState!
        }

        // Jika tidak ada klik lanjutan, atau sudah selesai pukulan ke-3, akhiri serangan!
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