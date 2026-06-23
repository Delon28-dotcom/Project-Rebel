using UnityEngine;

public class PlayerWallSlideState : PlayerState
{
    private float wallSlideSpeed = -2f; 
    
    // ==========================================
    // KONTROL JARAK DINDING
    // ==========================================
    private float offsetDindingKanan = 0.1f; 
    private float offsetDindingKiri = -0.1f;  

    public PlayerWallSlideState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        player.anim.SetBool("IsWallSliding", true);
        
        // Terapkan geseran yang berbeda tergantung karakter sedang menghadap mana
        if (player.facingDirection == 1) 
        {
            player.anim.transform.localPosition = new Vector3(offsetDindingKanan, 0f, 0f);
        }
        else 
        {
            player.anim.transform.localPosition = new Vector3(offsetDindingKiri, 0f, 0f);
        }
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
        player.anim.SetBool("IsWallSliding", false);
        // Kembalikan visual ke tengah
        player.anim.transform.localPosition = Vector3.zero;
    }
}