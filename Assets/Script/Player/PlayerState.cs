using UnityEngine;

public abstract class PlayerState
{
    protected Player player;
    
    // DAFTARKAN VARIABEL DI SINI agar bisa diakses oleh kelas anak
    protected Rigidbody2D rb;
    protected Animator anim;
    protected Damage damage;
    
    protected Combat combat;
    protected Magic magic; 

    // Constructor
    public PlayerState(Player player)
    {
        this.player = player;
        
        // Sekarang variabel-variabel ini sudah dideklarasikan, maka ini akan berjalan
        this.rb = player.GetComponent<Rigidbody2D>();
        this.anim = player.GetComponentInChildren<Animator>(); // Menggunakan GetComponentInChildren biasanya lebih aman untuk model karakter
        this.damage = player.GetComponentInChildren<Damage>();
        
        this.combat = player.combat;
        this.magic = player.magic; 
    }

    // Fungsi-fungsi dasar FSM
    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
    
    public virtual void AttackAnimationFinished() { } 
}