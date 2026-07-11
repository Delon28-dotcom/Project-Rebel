using UnityEngine;

public class PlayerLedgeClimbState : PlayerState
{
    private float timer;

    public PlayerLedgeClimbState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        player.anim.Play("Ledge Climb"); // Memainkan animasi panjat
        
        // Kembalikan kecepatan pemutaran animasi ke normal
        player.anim.speed = 1f;
        
        player.PlaySound(player.climbSound);

        // Kunci posisi pemain di tempat saat memanjat
        player.rb.gravityScale = 0f;
        player.rb.linearVelocity = Vector2.zero;

        // Geser visual sprite secara terpisah agar animasi panjat sejajar
        // (Tidak dikali facingDirection karena parent scale X sudah menangani mirroring otomatis)
        float spriteX = player.ledgeClimbVisualOffset.x;
        float spriteY = player.InitialSpriteLocalY + player.ledgeClimbVisualOffset.y;
        player.anim.transform.localPosition = new Vector3(spriteX, spriteY, 0f);

        timer = player.ledgeClimbDuration;
    }

    public override void Exit()
    {
        base.Exit();
        // Kembalikan gravitasi normal
        player.rb.gravityScale = player.normalGravity;
        player.rb.linearVelocity = Vector2.zero; // Hentikan momentum kecepatan sisa

        // Kembalikan visual ke tengah
        player.anim.transform.localPosition = new Vector3(0f, player.InitialSpriteLocalY, 0f);
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            // Teleportasi presisi menggunakan koordinat platform yang dikunci di LedgeClimbPos (Referensi AlexDev)
            player.rb.position = player.LedgeClimbPos;

            // Paksa pembaruan posisi transform fisik agar koordinat groundCheck sinkron seketika
            Physics2D.SyncTransforms();

            // Paksa pengecekan ground secara langsung agar isGrounded bernilai true semenjak frame ini
            player.CheckGrounded();

            // Kembali ke state diam
            player.ChangeState(player.IdleState);
        }
    }
}
