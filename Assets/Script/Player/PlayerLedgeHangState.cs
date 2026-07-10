using UnityEngine;

public class PlayerLedgeHangState : PlayerState
{
    private float hangDuration = 0.15f; // Waktu jeda menggantung sebelum memanjat otomatis
    private float timer;

    public PlayerLedgeHangState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        player.anim.Play("Hang"); // Memainkan animasi gantungan
        
        // Hentikan total pergerakan dan gravitasi saat bergantung
        player.rb.gravityScale = 0f;
        player.rb.linearVelocity = Vector2.zero;
        timer = hangDuration;
    }

    public override void Exit()
    {
        base.Exit();
        // Kembalikan gravitasi ke kondisi normal saat melepas gantungan
        player.rb.gravityScale = player.normalGravity;
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;

        // Setelah jeda singkat, otomatis panjat ke atas platform
        if (timer <= 0)
        {
            player.ChangeState(player.LedgeClimbState);
            return;
        }

        // Pemain tetap bisa membatalkan/menjatuhkan diri secara manual dengan tombol arah Bawah
        if (player.MoveInput.y < -0.5f)
        {
            player.ChangeState(player.FallState);
            return;
        }
    }
}
