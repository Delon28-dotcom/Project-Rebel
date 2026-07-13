using UnityEngine;

public class PlayerRollState : PlayerState
{
    private float slideTimer;
    private float slideStopTimer;
    private bool isStopping;

    public PlayerRollState(Player player) : base(player) { }

    public override void Enter()
    {
        player.RollPressed = false; // Konsumsi input roll
        isStopping = false;
        slideTimer = player.slideDuration;
        
        player.SetColliderSlide();
        player.anim.Play("Dash");
        player.PlaySound(player.rollSound);
        
        // Aktifkan kekebalan saat roll dimulai
        player.health.isInvulnerable = true;
    }

    public override void Exit()
    {
        base.Exit();
        // Matikan kekebalan setelah roll selesai
        player.health.isInvulnerable = false;
    }

    public override void LogicUpdate()
    {
        // --- FITUR BARU: JUMP CANCEL ---
        // Jika tombol lompat ditekan saat sedang roll
        if (player.JumpPressed && player.isGrounded)
        {
            // Cek dulu, apakah ada atap/lorong sempit di atas kepala?
            bool ceilingHit = Physics2D.OverlapCircle(player.headCheck.position, player.headCheckRadius, player.groundLayer);
            
            // Jika di atas aman (tidak ada atap), boleh cancel animasi dan melompat!
            if (!ceilingHit)
            {
                player.SetColliderNormal(); // Kembalikan ukuran hitbox jadi tinggi
                player.ChangeState(player.JumpState); // Langsung pindah ke status Lompat
                return; // Hentikan kode di bawahnya agar roll benar-benar batal
            }
        }
        // -------------------------------

        // Logika Timer Roll Biasa
        if (!isStopping)
        {
            slideTimer -= Time.deltaTime;

            if (slideTimer <= 0)
            {
                bool ceilingHit = Physics2D.OverlapCircle(player.headCheck.position, player.headCheckRadius, player.groundLayer);

                if (ceilingHit)
                {
                    slideTimer = player.slideDuration; 
                    player.anim.Play("Dash");
                }
                else
                {
                    isStopping = true;
                    slideStopTimer = player.slideStopDuration;
                    player.SetColliderNormal(); 
                }
            }
        }
        else
        {
            slideStopTimer -= Time.deltaTime;
            
            // Pengereman selesai
            if (slideStopTimer <= 0)
            {
                if (Mathf.Abs(player.MoveInput.x) > 0.1f) player.ChangeState(player.MoveState);
                else player.ChangeState(player.IdleState);
            }
        }
    }

    public override void PhysicsUpdate()
    {
        if (!isStopping)
        {
            // Mendorong maju saat roll
            player.rb.linearVelocity = new Vector2(player.slideSpeed * player.facingDirection, player.rb.linearVelocity.y);
        }
        else
        {
            // Rem mendadak setelah roll selesai
            player.rb.linearVelocity = new Vector2(0, player.rb.linearVelocity.y);
        }
    }
}