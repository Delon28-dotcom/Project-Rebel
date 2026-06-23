using UnityEngine;

public class PlayerWallJumpState : PlayerState
{
    public PlayerWallJumpState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        // Memanggil fungsi Enter bawaan (opsional, tergantung isi PlayerState Anda)
        base.Enter(); 
        
        // KUNCI UTAMA: 
        // X = 0f (Karakter TIDAK akan terpental ke belakang)
        // Y = Mengambil nilai "wallJumpUpForce" yang sudah Anda atur di Inspector!
        player.rb.linearVelocity = new Vector2(0f, player.wallJumpUpForce);
    }

    public override void LogicUpdate()
    {
        // Segera setelah gaya fisika ke atas tereksekusi, 
        // lemparkan kembali ke JumpState (status mengudara biasa)
        // Ini memastikan pemain bisa langsung menekan arah dinding lagi untuk kembali menempel
        player.ChangeState(player.JumpState); 
    }
}