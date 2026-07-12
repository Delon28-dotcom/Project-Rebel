using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player player) : base(player) { }

    public override void Enter()
    {
        player.anim.Play("Idle"); 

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
        // Jika tidak di tanah (misal jatuh dari tebing), pindah ke FallState
        if (!player.isGrounded)
        {
            player.ChangeState(player.FallState);
            return;
        }

        player.Flip();

        // 1. Prioritas Tertinggi: Ultimate
        if (player.UltPressed)
        {
            player.ChangeState(player.UltState);
            return;
        }

        // 2. Sihir / Teleport
        if (player.SpellcastPressed && magic != null && magic.CanCast)
        {
            player.ChangeState(player.SpellcastState);
            return;
        }

        // 3. Heavy Attack / Guard Break
        if (player.GBPressed && combat != null && combat.CanAttack)
        {
            player.ChangeState(player.GBAttackState);
            return;
        }

        // 4. Serangan Fisik Biasa (Combo)
        if (player.AttackPressed && combat != null && combat.CanAttack)
        {
            player.ChangeState(player.AttackState);
            return;
        }

        /* NONAKTIFKAN SEMENTARA: JONGKOK (CROUCH)
        // 5. Jongkok (Crouch)
        if ((player.MoveInput.y < -0.5f || player.CrouchPressed) && player.isGrounded)
        {
            player.ChangeState(player.CrouchState);
            return;
        }
        */

        // 6. Roll / Menghindar
        if (player.RollPressed && player.isGrounded)
        {
            player.ChangeState(player.RollState);
            return;
        }

        // 7. Melompat
        if (player.JumpPressed && player.isGrounded)
        {
            player.ChangeState(player.JumpState);
            return;
        }

        // 8. Bergerak (Walk/Run)
        if (Mathf.Abs(player.MoveInput.x) > 0.1f)
        {
            player.ChangeState(player.MoveState);
            return;
        }

        // Rem total kecepatan horizontal agar tidak bergeser saat Idle
        player.rb.linearVelocity = new Vector2(0, player.rb.linearVelocity.y);
    }
}