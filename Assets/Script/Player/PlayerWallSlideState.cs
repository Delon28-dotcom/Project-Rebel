using UnityEngine;

public class PlayerWallSlideState : PlayerState
{
    private float wallSlideSpeed = -2f; 
    
    // ==========================================
    // KONTROL JARAK VISUAL DARI DINDING
    // Semakin besar nilainya, semakin jauh sprite didorong menjauh dari dinding (mencegah amblas)
    // ==========================================
    private float wallVisualOffset = 0.65f; 

    public PlayerWallSlideState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        player.anim.Play("Wall Slide");
        
        // Karena parent GameObject di-flip skala X-nya ketika menghadap kiri,
        // posisi X negatif lokal akan selalu mendorong sprite ke belakang (menjauhi dinding)
        float targetX = -wallVisualOffset;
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
    }

    public override void PhysicsUpdate()
    {
        // Tetap merosot ke bawah
        player.rb.linearVelocity = new Vector2(0f, wallSlideSpeed);
    }

    public override void Exit()
    {
        // Kembalikan visual ke tengah sesuai dengan offset awal Anda
        player.anim.transform.localPosition = new Vector3(0f, player.InitialSpriteLocalY, 0f);
    }
}