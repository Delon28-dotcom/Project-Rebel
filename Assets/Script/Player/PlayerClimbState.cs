using UnityEngine;

public class PlayerClimbState : PlayerState
{
    private string currentAnimName;

    public PlayerClimbState(Player player) : base(player) { }

    public override void Enter()
    {
        base.Enter();
        currentAnimName = ""; // Reset nama animasi saat masuk
        
        // Hentikan gravitasi agar tidak merosot jatuh
        player.rb.gravityScale = 0f;
        player.rb.linearVelocity = Vector2.zero;

        // Geser sprite menempel dinding menggunakan offset visual yang sama dengan Wall Slide
        float targetX = -player.climbVisualOffset;
        player.anim.transform.localPosition = new Vector3(targetX, player.InitialSpriteLocalY, 0f);

        // Pemicu animasi awal
        UpdateAnimation();
    }

    public override void Exit()
    {
        base.Exit();
        // Kembalikan gravitasi normal
        player.rb.gravityScale = player.normalGravity;

        // Kembalikan kecepatan pemutaran animasi ke normal
        player.anim.speed = 1f;

        // Reset kembali posisi visual sprite ke tengah
        player.anim.transform.localPosition = new Vector3(0f, player.InitialSpriteLocalY, 0f);
    }

    public override void LogicUpdate()
    {
        // 1. Lompat dari memanjat (Wall Jump)
        if (player.JumpPressed)
        {
            player.JumpPressed = false;
            player.ChangeState(player.WallJumpState);
            return;
        }

        // 2. Lepas pegangan jika menekan tombol arah menjauhi dinding
        if (Mathf.Abs(player.MoveInput.x) > 0.1f && Mathf.Sign(player.MoveInput.x) != player.facingDirection)
        {
            player.ChangeState(player.FallState);
            return;
        }

        // 3. Jika tidak lagi menempel dinding: cek apakah ada ledge dulu sebelum jatuh
        if (!player.IsTouchingWall)
        {
            // Prioritaskan deteksi ledge saat player memanjat ke atas dan mencapai ujung dinding
            if (player.MoveInput.y > 0.1f)
            {
                Vector2 hangPos, climbPos;
                if (player.CheckForLedge(out hangPos, out climbPos))
                {
                    player.LedgeHangPos = hangPos;
                    player.LedgeClimbPos = climbPos;
                    player.ChangeState(player.LedgeHangState);
                    return;
                }
            }

            player.ChangeState(player.FallState);
            return;
        }

        // 4. Jika menyentuh tanah dan memanjat turun
        if (player.isGrounded && player.MoveInput.y < -0.1f)
        {
            player.ChangeState(player.IdleState);
            return;
        }

        // 5. Kontrol Kecepatan
        if (Mathf.Abs(player.MoveInput.y) > 0.1f)
        {
            // Bergerak ke atas/bawah
            player.rb.linearVelocity = new Vector2(0f, player.MoveInput.y * player.climbSpeed);
        }
        else
        {
            // Diam di tempat
            player.rb.linearVelocity = Vector2.zero;
        }

        // 6. Deteksi Ledge saat memanjat ke atas (dinding masih tersentuh)
        // Ini menangkap kasus saat player tepat berada setinggi tepi platform
        if (player.MoveInput.y > 0.1f)
        {
            Vector2 hangPos, climbPos;
            if (player.CheckForLedge(out hangPos, out climbPos))
            {
                player.LedgeHangPos = hangPos;
                player.LedgeClimbPos = climbPos;
                player.ChangeState(player.LedgeHangState);
                return;
            }
        }

        // 7. Sinkronisasi Animasi secara dinamis
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (player.MoveInput.y > 0.1f)
        {
            PlayAnimation("Climb");
            player.anim.speed = 1f;
        }
        else if (player.MoveInput.y < -0.1f)
        {
            PlayAnimation("Wall Slide");
            player.anim.speed = 1f;
        }
        else
        {
            PlayAnimation("Wall Slide");
            player.anim.speed = 0f; // Jeda animasi saat diam
        }
    }

    private void PlayAnimation(string animName)
    {
        // Cegah pemanggilan anim.Play setiap frame agar animasi tidak ter-reset ke frame pertama
        if (currentAnimName != animName)
        {
            currentAnimName = animName;
            player.anim.Play(animName);
        }
    }
}
