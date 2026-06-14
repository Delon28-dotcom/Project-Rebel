using UnityEngine;

public class EnemyPatrolState : EnemyState
{
    // Beri nama variabel sesuai parameter Bool di jendela Animator Unity Anda
    protected override string animBoolName => "IsWalking"; 

    public EnemyPatrolState(Enemy enemy) : base(enemy)
    {
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        // 1. Cek apakah ada pemain di sekitar?
        if (enemy.Senses.GetChaseTarget() != null)
        {
            enemy.StateMachine.ChangeState(new EnemyChaseState(enemy));
            return;
        }

        // 2. Jika tidak ada pemain, patroli biasa (balik badan jika ada tebing/tembok)
        if (enemy.Senses.IsHittingWall() || enemy.Senses.IsAtCliff())
        {
            enemy.Flip();
        }

        rb.linearVelocity = new Vector2(config.patrolSpeed * enemy.FacingDirection, rb.linearVelocity.y);
    }
}