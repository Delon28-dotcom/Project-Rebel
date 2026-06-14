using UnityEngine;

public class PlayerDamagedState : PlayerState
{
    private float knockbackVelocity;
    private float knockbackDuration;

    public PlayerDamagedState(Player player) : base(player) { }

    public void SetParameters(int knockbackDirection)
    {
        // Sekarang 'damage' sudah dikenali karena ada di PlayerState
        knockbackVelocity = knockbackDirection * damage.knockbackForce;
    }

    public override void Enter()
    {
        base.Enter();
        // Langsung akses 'anim' dan 'rb'
        anim.SetBool("isDamaged", true);
        
        knockbackDuration = damage.knockbackDuration;
        rb.linearVelocity = new Vector2(knockbackVelocity, rb.linearVelocity.y);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        
        knockbackDuration -= Time.deltaTime;
        
        if (knockbackDuration <= 0)
        {
            player.ChangeState(player.IdleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool("isDamaged", false);
    }
}