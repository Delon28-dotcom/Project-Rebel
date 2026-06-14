using UnityEngine;

public class EnemyChaseState : EnemyState
{
    protected override string animBoolName => "IsRunning"; 
    private Transform target;

    public EnemyChaseState(Enemy enemy) : base(enemy)
    {
    }

    public override void Enter()
    {
        Debug.Log("<color=green>Enemy MULAI MENGEJAR.</color>");
        base.Enter();
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        target = senses.GetChaseTarget();

        // Target hilang -> kembali Patrol
        if (target == null)
        {
            // REM DULU, BARU PISAH STATE
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            stateMachine.ChangeState(new EnemyPatrolState(enemy));
            return;
        }

        enemy.FaceTarget(target);

        float distance = Mathf.Abs(target.position.x - enemy.transform.position.x);

        // SYARAT SERANG (Sesuai tutorial video)
        if (distance <= config.meleeRange && combat.CanMeleeAttack())
        {
            // REM DULU, BARU PISAH STATE
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            stateMachine.ChangeState(new MeleeAttackState(enemy));
            return;
        }

        // SYARAT NGEREM (Cooldown aktif/sudah dekat)
        if (distance <= config.stopDistance)
        {
            // REM DULU, BARU PISAH STATE
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            stateMachine.ChangeState(new EnemyIdleState(enemy));
            return;
        }

        // JIKA TIDAK ADA HALANGAN, BARU LARI
        if (!senses.IsAtCliff() && !senses.IsHittingWall())
        {
            rb.linearVelocity = new Vector2(config.chaseSpeed * enemy.FacingDirection, rb.linearVelocity.y);
        }
        else
        {
            // Jika jurang/tembok, berdiam diri (atau Patrol)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }
}