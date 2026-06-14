using UnityEngine;

public class MeleeAttackState : EnemyState
{
    // Pastikan huruf besar/kecilnya sama dengan parameter Animator
    protected override string animBoolName => "IsAttacking"; 

    public MeleeAttackState(Enemy enemy) : base(enemy)
    {
    }

    public override void Enter()
    {
        // 1. TAMBAHKAN DEBUG UNTUK MELIHAT APAKAH OTAK AI MASUK KE SINI
        Debug.Log("<color=red>Enemy MENGANGKAT PEDANG!</color>");
        
        base.Enter();
        
        // 2. KOREKSI FISIKA: Hentikan sisa momentum di sumbu X
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        
        // 3. KUNCI MUTLAK: Selama animasi pukul berjalan, paksa kecepatan maju/mundur menjadi 0!
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    // Fungsi ini akan dieksekusi oleh Animation Event tepat saat frame animasi selesai
    public override void OnAnimationFinished()
    {
        // Pindah kembali ke status Idle setelah tebasan selesai secara visual
        stateMachine.ChangeState(new EnemyIdleState(enemy));
    }
    
    public override void Exit()
    {
        Debug.Log("<color=white>Enemy MENURUNKAN PEDANG.</color>");
        base.Exit();
    }
}