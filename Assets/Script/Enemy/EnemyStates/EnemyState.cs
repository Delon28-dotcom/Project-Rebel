using UnityEngine;

public abstract class EnemyState 
{
    // --- KOMPONEN WAJIB ---
    protected Enemy enemy;
    protected EnemyConfig config;
    protected Rigidbody2D rb; 
    protected Animator anim;
    
    // --- KOMPONEN MODULAR ---
    protected Enemy_Combat combat;
    
    // KOREKSI 1: Menggunakan nama kelas yang benar (EnemySenses, bukan Enemy_Senses)
    protected EnemySenses senses;          
    
    // KOREKSI 2: Menggunakan nama kelas yang benar (EnemyStateMachine, bukan StateMachine)
    protected EnemyStateMachine stateMachine; 

    // Nama parameter animasi di Unity Animator
    protected virtual string animBoolName { get; } = null; 

    // Constructor: Dipanggil saat sebuah State baru diciptakan
    public EnemyState(Enemy enemy)
    {
        this.enemy = enemy;
        
        // Mengambil referensi dari komponen utama Enemy
        this.config = enemy.Config;
        this.rb = enemy.RB;
        this.anim = enemy.Anim;
        
        // Pastikan variabel Senses, StateMachine, dan Combat di skrip Enemy.cs 
        // memiliki properti getter (misal: public Enemy_Combat Combat { get; private set; })
        this.combat = enemy.Combat; 
        this.senses = enemy.Senses;
        this.stateMachine = enemy.StateMachine; 
    }

    public virtual void Enter() 
    {
        // Gunakan operator ?. untuk memastikan anim tidak null sebelum memanggil SetBool
        if (animBoolName != null)
        {
            anim?.SetBool(animBoolName, true);
        }
    }

    public virtual void LogicUpdate() { }
    
    public virtual void PhysicsUpdate() { }

    public virtual void Exit() 
    {
        // Mencegah NullReferenceException jika Animator belum dipasang
        if (animBoolName != null)
        {
            anim?.SetBool(animBoolName, false);
        }
    }

    // Fungsi yang dipanggil oleh Animation Event di Unity
    public virtual void OnAnimationFinished() 
    { 
    }
}