using UnityEngine;

public abstract class PlayerState
{
    protected Player player;
    protected Combat combat;
    protected Magic magic; // Referensi untuk komponen sihir

    // Constructor
    public PlayerState(Player player)
    {
        this.player = player;
        
        // Menyimpan referensi agar state lain tidak perlu memanggil GetComponent berulang kali
        this.combat = player.combat;
        this.magic = player.magic; 
    }

    // Fungsi-fungsi dasar FSM
    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
    
    // Fungsi virtual agar bisa di-override oleh State yang membutuhkan sinyal dari animasi 
    // (misalnya PlayerAttackState dan PlayerSpellcastState)
    public virtual void AttackAnimationFinished() { } 
}