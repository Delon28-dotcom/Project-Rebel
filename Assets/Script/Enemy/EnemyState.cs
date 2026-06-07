using UnityEngine;

public abstract class EnemyState 
{
    protected Enemy enemy;
    protected EnemyConfig config;
    public Rigidbody2D rb;
    protected Animator anim;

    // Nama variabel Bool di Animator untuk state ini
    protected virtual string animBoolName { get; } = null; 

    public EnemyState(Enemy enemy)
    {
        this.enemy = enemy;
        this.config = enemy.Config;
        this.rb = enemy.RB;
        this.anim = enemy.Anim;
    }

    public virtual void Enter() 
    {
        if (animBoolName != null)
        {
            anim.SetBool(animBoolName, true);
        }
    }

    public virtual void LogicUpdate() { }
    
    public virtual void PhysicsUpdate() { }

    public virtual void Exit() 
    {
        if (animBoolName != null)
        {
            anim.SetBool(animBoolName, false);
        }
    }
}