using UnityEngine;

public class PlayerDamagedState : PlayerState
{
    private float knockbackVelocity;
    private float knockbackDuration;

    public PlayerDamagedState(Player player) : base(player) { }

    public void SetParameters(int knockbackDirection)
    {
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

        Debug.Log("<color=cyan>ANIMASI TERLUKA HARUSNYA MAIN SEKARANG!</color>");
        
        player.anim.Play("Hurt");
        player.PlaySound(player.hurtSound);
        
        knockbackDuration = damage.knockbackDuration;
        rb.linearVelocity = new Vector2(knockbackVelocity, rb.linearVelocity.y);
    }

    // Menggunakan PhysicsUpdate karena kita memodifikasi fisika (Rigidbody)
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        
        // Gunakan fixedDeltaTime karena kita berada di siklus pembaruan fisika
        knockbackDuration -= Time.fixedDeltaTime;
        
        if (knockbackDuration <= 0)
        {
            // KOREKSI MUTLAK: Rem total momentum pemain agar tidak terus meluncur!
            // Kita pertahankan sumbu Y agar gravitasi tetap bekerja jika pemain sedang di udara.
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            
            // Pindah ke IdleState (Tetap menggunakan 'I' kapital sesuai struktur Player.cs Anda)
            player.ChangeState(player.IdleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}