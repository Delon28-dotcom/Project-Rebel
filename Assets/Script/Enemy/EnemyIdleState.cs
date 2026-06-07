using UnityEngine;

public class EnemyIdleState : EnemyState
{
    protected override string animBoolName => "IsIdling"; // Pastikan parameter Animator persis ejaannya
    private Transform target;

    public EnemyIdleState(Enemy enemy) : base(enemy)
    {
    }

    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = Vector2.zero; // Berhenti total
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        target = enemy.Senses.GetChaseTarget();

        // Jika target kabur, kembali patroli
        if (target == null)
        {
            enemy.StateMachine.ChangeState(new EnemyPatrolState(enemy));
            return;
        }

        // Selalu awasi (hadap) target meskipun sedang diam
        enemy.FaceTarget(target);

        // Terus tahan kecepatan agar 0 saat diam berjaga
        float distance = Mathf.Abs(target.position.x - enemy.transform.position.x);
        if (distance <= config.turnThreshold)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Jika target masih ada, tapi kita tidak terhalang rintangan dan tidak terlalu dekat, maka KEJAR!
        if (!enemy.Senses.IsAtCliff() && !enemy.Senses.IsHittingWall())
        {
            enemy.StateMachine.ChangeState(new EnemyChaseState(enemy));
            return;
        }
    }
}