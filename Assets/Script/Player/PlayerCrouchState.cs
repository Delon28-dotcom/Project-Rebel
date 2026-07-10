using UnityEngine;

public class PlayerCrouchState : PlayerState
{
    public PlayerCrouchState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        player.anim.Play("crouch"); // Pemicu animasi jongkok (case-sensitive)
        player.SetColliderSlide();   // Kecilkan collider agar bisa melewati lorong sempit
    }

    public override void Exit()
    {
        base.Exit();
        player.SetColliderNormal();  // Kembalikan ukuran collider semula
    }

    public override void LogicUpdate()
    {
        player.Flip();

        // 1. Jika tombol bawah dilepas dan tombol crouch dilepas (ingin berdiri)
        if (player.MoveInput.y >= -0.5f && !player.CrouchPressed)
        {
            // Cek apakah ada atap di atas kepala sebelum berdiri
            bool ceilingHit = Physics2D.OverlapCircle(player.headCheck.position, player.headCheckRadius, player.groundLayer);
            if (!ceilingHit)
            {
                if (Mathf.Abs(player.MoveInput.x) > 0.1f)
                    player.ChangeState(player.MoveState);
                else
                    player.ChangeState(player.IdleState);
                return;
            }
        }

        // 2. Aksi lain saat jongkok (bisa langsung berguling / menghindari musuh)
        if (player.RollPressed)
        {
            player.ChangeState(player.RollState);
            return;
        }

        // 3. Menyerang dari posisi jongkok
        if (player.AttackPressed && combat != null && combat.CanAttack)
        {
            player.ChangeState(player.AttackState);
            return;
        }
        else if (player.GBPressed && combat != null && combat.CanAttack)
        {
            player.ChangeState(player.GBAttackState);
            return;
        }

        // Hentikan kecepatan horizontal saat jongkok diam
        player.rb.linearVelocity = new Vector2(0f, player.rb.linearVelocity.y);
    }
}
