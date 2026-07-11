using UnityEngine;

public class PlayerWallSlideState : PlayerState
{
    public PlayerWallSlideState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        player.anim.Play("Wall Slide");
        
        // Matikan gravitasi sementara agar kecepatan meluncur murni dikontrol oleh parameter
        player.rb.gravityScale = 0f;
        player.rb.linearVelocity = new Vector2(player.rb.linearVelocity.x, 0f);

        // Karena parent GameObject di-flip skala X-nya ketika menghadap kiri,
        // posisi X negatif lokal akan selalu mendorong sprite ke belakang (menjauhi dinding)
        float targetX = -player.wallSlideVisualOffset;
        player.anim.transform.localPosition = new Vector3(targetX, player.InitialSpriteLocalY, 0f);
    }

    public override void LogicUpdate()
    {
        // 1. Jika tombol lompat ditekan
        if (player.JumpPressed)
        {
            player.JumpPressed = false; 
            // Kirim ke WallJumpState untuk melakukan lompatan!
            player.ChangeState(player.WallJumpState);
            return;
        }

        // 2. Jika menyentuh tanah
        if (player.isGrounded)
        {
            player.ChangeState(player.IdleState);
            return;
        }

        // 3. Jika lepas dari dinding
        if (!player.IsTouchingWall || Mathf.Abs(player.MoveInput.x) < 0.1f)
        {
            player.ChangeState(player.JumpState); 
            return;
        }

        // 4. Masuk ke memanjat jika menekan tombol arah Atas/Bawah
        if (Mathf.Abs(player.MoveInput.y) > 0.1f)
        {
            player.ChangeState(player.ClimbState);
            return;
        }
    }

    public override void PhysicsUpdate()
    {
        // Tetap merosot ke bawah
        player.rb.linearVelocity = new Vector2(0f, player.wallSlideSpeed);
    }

    public override void Exit()
    {
        // Kembalikan gravitasi normal saat keluar dari slide
        player.rb.gravityScale = player.normalGravity;

        // Kembalikan visual ke tengah sesuai dengan offset awal Anda
        player.anim.transform.localPosition = new Vector3(0f, player.InitialSpriteLocalY, 0f);
    }
}