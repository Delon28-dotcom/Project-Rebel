using UnityEngine;

public class EnemyIdleState : EnemyState
{
    protected override string animBoolName => "IsIdling"; 
    private Transform target;

    public EnemyIdleState(Enemy enemy) : base(enemy)
    {
    }

    public override void Enter()
    {
        Debug.Log("<color=white>Enemy BERDIAM DIRI.</color>");
        base.Enter();
        // Hentikan pergerakan seketika
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        target = senses.GetChaseTarget();

        // Target hilang -> Patrol
        if (target == null)
        {
            // REM DULU, BARU PISAH STATE
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            stateMachine.ChangeState(new EnemyPatrolState(enemy));
            return;
        }

        enemy.FaceTarget(target);

        float distance = Mathf.Abs(target.position.x - enemy.transform.position.x);

        // SYARAT SERANG (Pemain masih di jarak pukul)
        if (distance <= config.meleeRange && combat.CanMeleeAttack())
        {
            // REM DULU, BARU PISAH STATE
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            stateMachine.ChangeState(new MeleeAttackState(enemy));
            return;
        }

        // SYARAT KEJAR LAGI (Pemain melarikan diri mundur)
        if (distance > config.stopDistance)
        {
            if (!senses.IsAtCliff() && !senses.IsHittingWall())
            {
                // JIKA JAUH, BARU LARI (STATE LAIN AKAN BERIKAN VELOCITY)
                stateMachine.ChangeState(new EnemyChaseState(enemy));
                return;
            }
        }
    }
}