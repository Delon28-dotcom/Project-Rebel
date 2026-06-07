using UnityEngine;

public class PlayerWallSlideState : PlayerState
{
    private float wallSlideSpeed = -2f; 
    
    // ==========================================
    // KONTROL JARAK DINDING (Ubah angka ini di kode jika masih berjarak/tembus)
    // ==========================================
    private float offsetDindingKanan = 0.1f; // Geseran saat menempel di tembok Kanan
    private float offsetDindingKiri = -0.1f;   // Geseran saat menempel di tembok Kiri

    public PlayerWallSlideState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        player.anim.SetBool("IsWallSliding", true);
        
        // Terapkan geseran yang berbeda tergantung karakter sedang menghadap mana
        if (player.facingDirection == 1) // Menghadap Kanan (Nempel dinding kanan)
        {
            player.anim.transform.localPosition = new Vector3(offsetDindingKanan, 0f, 0f);
        }
        else // Menghadap Kiri (Nempel dinding kiri)
        {
            player.anim.transform.localPosition = new Vector3(offsetDindingKiri, 0f, 0f);
        }
    }

    public override void LogicUpdate()
    {
        if (player.JumpPressed)
        {
            player.JumpPressed = false; 
            player.ChangeState(player.WallJumpState);
            return;
        }

        if (player.isGrounded)
        {
            player.ChangeState(player.IdleState);
            return;
        }

        if (!player.IsTouchingWall || Mathf.Abs(player.MoveInput.x) < 0.1f)
        {
            player.ChangeState(player.JumpState); 
            return;
        }
    }

    public override void PhysicsUpdate()
    {
        player.rb.linearVelocity = new Vector2(0f, wallSlideSpeed);
    }

    public override void Exit()
    {
        player.anim.SetBool("IsWallSliding", false);
        
        // Kembalikan visual ke tengah saat melompat/lepas dari dinding
        player.anim.transform.localPosition = Vector3.zero;
    }
}