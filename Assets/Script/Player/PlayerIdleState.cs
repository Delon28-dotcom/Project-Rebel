using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player player) : base(player) { }

    public override void Enter()
    {
        
        player.anim.SetInteger("AnimState", 0); 

        // Menghapus memori input hantu (Anti Input-Buffering Bug)
        player.anim.ResetTrigger("Jump");
        player.anim.ResetTrigger("Roll");
        player.JumpPressed = false;
        player.RollPressed = false;
        player.AttackPressed = false;
        player.SpellcastPressed = false;
    }

    public override void LogicUpdate()
    {
        player.Flip();

        // 1. Prioritas Tertinggi: Sihir / Teleport
        if (player.SpellcastPressed && magic != null && magic.CanCast)
        {
            player.ChangeState(player.SpellcastState);
            return;
        }

        // 2. Prioritas Kedua: Serangan Fisik (Combo)
        if (player.AttackPressed && combat != null && combat.CanAttack)
        {
            player.ChangeState(player.AttackState);
            return;
        }

        // 3. Prioritas Ketiga: Roll / Menghindar
        if (player.RollPressed && player.isGrounded)
        {
            player.ChangeState(player.RollState);
        }
        // 4. Prioritas Keempat: Melompat
        else if (player.JumpPressed && player.isGrounded)
        {
            player.ChangeState(player.JumpState);
        }
        // 5. Prioritas Kelima: Bergerak
        else if (Mathf.Abs(player.MoveInput.x) > 0.1f)
        {
            player.ChangeState(player.MoveState);
        }
        player.rb.linearVelocity = new Vector2(0, player.rb.linearVelocity.y);
    }
}