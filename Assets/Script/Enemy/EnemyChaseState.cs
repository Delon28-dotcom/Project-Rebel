using UnityEngine;

public class EnemyChaseState : EnemyState
{
    protected override string animBoolName => "IsRunning"; // Pastikan parameter Animator persis ejaannya
    private Transform target;

    public EnemyChaseState(Enemy enemy) : base(enemy)
    {
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        // 1. Dapatkan posisi target (pemain)
        target = enemy.Senses.GetChaseTarget();

        // Jika pemain kabur dari jangkauan, kembali patroli
        if (target == null)
        {
            enemy.StateMachine.ChangeState(new EnemyPatrolState(enemy));
            return;
        }

        // 2. Hadap ke arah target
        enemy.FaceTarget(target);

        // 3. Cek jarak. Jika sudah terlalu dekat dengan pemain, berhenti (masuk ke Idle State)
        float distance = Mathf.Abs(target.position.x - enemy.transform.position.x);
        if (distance <= config.turnThreshold)
        {
            enemy.StateMachine.ChangeState(new EnemyIdleState(enemy));
            return;
        }

        // 4. Jika di depannya ada tebing/dinding saat mengejar, berhentilah (masuk ke Idle State)
        if (enemy.Senses.IsAtCliff() || enemy.Senses.IsHittingWall())
        {
            rb.linearVelocity = Vector2.zero;
            enemy.StateMachine.ChangeState(new EnemyIdleState(enemy));
            return;
        }

        // 5. Eksekusi lari mengejar pemain
        rb.linearVelocity = new Vector2(config.chaseSpeed * enemy.FacingDirection, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        rb.linearVelocity = Vector2.zero; // Rem mendadak saat selesai mengejar
    }
}