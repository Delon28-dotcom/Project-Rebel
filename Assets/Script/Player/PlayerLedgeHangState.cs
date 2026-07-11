using UnityEngine;

public class PlayerLedgeHangState : PlayerState
{
    private float timer;
    private string currentAnimName;
    private bool playedHangIdle;

    public PlayerLedgeHangState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        currentAnimName = "";
        playedHangIdle = false;

        // Mainkan animasi awal "Hang"
        PlayAnimation("Hang");
        
        // Kembalikan kecepatan pemutaran animasi ke normal
        player.anim.speed = 1f;
        
        // Hentikan total pergerakan dan gravitasi saat bergantung
        player.rb.gravityScale = 0f;
        player.rb.linearVelocity = Vector2.zero;
        
        // Snap posisi fisik ke titik gantung presisi (Referensi AlexDev)
        player.rb.position = player.LedgeHangPos;

        // Geser visual sprite secara terpisah untuk menyelaraskan tangan dengan ujung ledge
        // (Tidak dikali facingDirection karena parent scale X sudah menangani mirroring otomatis)
        float spriteX = player.ledgeHangVisualOffset.x;
        float spriteY = player.InitialSpriteLocalY + player.ledgeHangVisualOffset.y;
        player.anim.transform.localPosition = new Vector3(spriteX, spriteY, 0f);
        
        timer = player.ledgeHangDuration;
    }

    public override void Exit()
    {
        base.Exit();
        // Kembalikan gravitasi ke kondisi normal saat melepas gantungan
        player.rb.gravityScale = player.normalGravity;

        // Kembalikan visual ke tengah
        player.anim.transform.localPosition = new Vector3(0f, player.InitialSpriteLocalY, 0f);
    }

    public override void LogicUpdate()
    {
        // 1. Pemain menekan Lompat (Space) untuk memulai pemanjatan ke atas platform
        if (player.JumpPressed)
        {
            player.JumpPressed = false; // Reset flag input
            player.ChangeState(player.LedgeClimbState);
            return;
        }

        // 2. Pemain menekan arah Bawah untuk menjatuhkan diri secara manual
        if (player.MoveInput.y < -0.5f)
        {
            player.ChangeState(player.FallState);
            return;
        }

        // 3. Jika waktu "Hang" habis, beralih ke animasi "Hang Idle" secara statis
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0 && !playedHangIdle)
            {
                playedHangIdle = true;
                PlayAnimation("Hang Idle");

                // Sesuaikan posisi visual sprite khusus untuk Hang Idle (mengatasi perbedaan pivot sprite)
                float spriteX = player.ledgeHangIdleVisualOffset.x;
                float spriteY = player.InitialSpriteLocalY + player.ledgeHangIdleVisualOffset.y;
                player.anim.transform.localPosition = new Vector3(spriteX, spriteY, 0f);
            }
        }
    }

    private void PlayAnimation(string animName)
    {
        if (currentAnimName != animName)
        {
            currentAnimName = animName;
            player.anim.Play(animName);
        }
    }
}
