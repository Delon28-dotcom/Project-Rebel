using UnityEngine;

public class PlayerLedgeClimbState : PlayerState
{
    private float climbDuration = 0.8f; // Durasi total animasi Ledge Climb Anda
    private float timer;

    public PlayerLedgeClimbState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        player.anim.Play("Ledge Climb"); // Memainkan animasi panjat
        player.PlaySound(player.climbSound);

        // Kunci posisi pemain di tempat saat memanjat
        player.rb.gravityScale = 0f;
        player.rb.linearVelocity = Vector2.zero;

        // Ubah collider menjadi trigger agar tidak bertabrakan dengan sudut dinding saat proses memanjat
        if (player.playerCollider != null)
        {
            player.playerCollider.isTrigger = true;
        }

        timer = climbDuration;
    }

    public override void Exit()
    {
        base.Exit();
        // Kembalikan gravitasi normal
        player.rb.gravityScale = player.normalGravity;
        player.rb.linearVelocity = Vector2.zero; // Hentikan momentum kecepatan sisa

        // Kembalikan collider menjadi solid kembali
        if (player.playerCollider != null)
        {
            player.playerCollider.isTrigger = false;
        }
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            // Geser posisi fisik pemain ke atas platform setelah selesai memanjat
            float climbOffsetHeight = 2.5f;   // Tinggi platform di atas titik gantung
            float climbOffsetForward = 1.0f;  // Jarak melangkah ke depan

            // Gunakan rb.position untuk teleportasi Rigidbody secara aman di Unity
            Vector2 targetPos = (Vector2)player.transform.position + new Vector2(player.facingDirection * climbOffsetForward, climbOffsetHeight);
            player.rb.position = targetPos;

            // Kembali ke state diam
            player.ChangeState(player.IdleState);
        }
    }
}
