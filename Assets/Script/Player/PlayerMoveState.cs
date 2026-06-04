using UnityEngine;

public class PlayerMoveState : PlayerState
{
    public PlayerMoveState(Player player) : base(player) { }

    public override void Enter()
    {
        player.anim.SetInteger("AnimState", 1);

        // Menghapus memori input hantu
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
        // 5. Prioritas Kelima: Berhenti berjalan
        else if (Mathf.Abs(player.MoveInput.x) <= 0.1f)
        {
            player.ChangeState(player.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        float currentSpeed = player.RunPressed ? player.runSpeed : player.walkSpeed;
        float targetSpeed = player.MoveInput.x * currentSpeed;
        player.rb.linearVelocity = new Vector2(targetSpeed, player.rb.linearVelocity.y);
    }
}