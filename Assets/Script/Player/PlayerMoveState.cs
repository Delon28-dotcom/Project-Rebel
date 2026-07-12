using UnityEngine;

public class PlayerMoveState : PlayerState
{
    private bool wasRunning;
    private float footstepTimer;

    public PlayerMoveState(Player player) : base(player) { }

    public override void Enter()
    {
        wasRunning = player.RunPressed;
        player.anim.Play(wasRunning ? "Run" : "Walk");

        // Menghapus memori input hantu
        player.JumpPressed = false;
        player.RollPressed = false;
        player.AttackPressed = false;
        player.SpellcastPressed = false;

        // Reset timer agar bunyi langkah pertama langsung dimainkan
        footstepTimer = 0f;
    }

    public override void Exit()
    {
        base.Exit();
        // Hentikan SFX langkah kaki ketika keluar dari state bergerak
        if (player.audioSource != null)
        {
            player.audioSource.Stop();
        }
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

        // Deteksi pergantian lari/jalan secara dinamis
        if (player.RunPressed != wasRunning)
        {
            wasRunning = player.RunPressed;
            player.anim.Play(wasRunning ? "Run" : "Walk");
        }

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

        // Berhenti bergerak
        if (Mathf.Abs(player.MoveInput.x) <= 0.1f)
        {
            player.ChangeState(player.IdleState);
            return;
        }

        // Pemicu SFX langkah kaki berdasarkan interval waktu
        footstepTimer -= Time.deltaTime;
        if (footstepTimer <= 0f)
        {
            if (player.RunPressed)
            {
                player.PlaySound(player.runSound);
                footstepTimer = player.runStepInterval;
            }
            else
            {
                player.PlaySound(player.walkSound);
                footstepTimer = player.walkStepInterval;
            }
        }
    }

    public override void PhysicsUpdate()
    {
        float currentSpeed = player.RunPressed ? player.runSpeed : player.walkSpeed;
        float targetSpeed = player.MoveInput.x * currentSpeed;
        player.rb.linearVelocity = new Vector2(targetSpeed, player.rb.linearVelocity.y);
    }
}