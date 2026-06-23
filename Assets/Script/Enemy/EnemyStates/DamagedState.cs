using UnityEngine;

public class DamagedState : EnemyState
{
    protected override string animBoolName => "isDamaged"; 
    
    private float knockbackVelocity;
    private float knockbackDuration;

    // Constructor khusus yang menerima data arah pentalan (knockbackDir)
    public DamagedState(Enemy enemy, int knockbackDir) : base(enemy)
    {
        knockbackVelocity = knockbackDir * config.knockbackForce;
    }

    public override void Enter()
    {
        base.Enter();
        
        knockbackDuration = config.knockbackDuration;
        
        // Langsung lemparkan musuh di frame pertama ia terkena serangan
        rb.linearVelocity = new Vector2(knockbackVelocity, rb.linearVelocity.y);
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        // Penghitung waktu mundur pentalan
        knockbackDuration -= Time.fixedDeltaTime;
        
        if (knockbackDuration <= 0)
        {
            // Matikan momentum pentalan
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            
            // Kembali ke status Idle (dan biarkan IdleState memutuskan apakah harus mengejar lagi)
            stateMachine.ChangeState(new EnemyIdleState(enemy));
        }
    }
}