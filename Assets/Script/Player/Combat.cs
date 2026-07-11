using UnityEngine;

public class Combat : MonoBehaviour
{
    public Player player;

    [Header("Basic Attack Settings")]
    public int basicDamage = 2;
    public float basicAttackRadius = 0.8f;

    [Header("Gunblade Attack Settings")]
    public int gbDamage = 4;
    public float gbAttackRadius = 1.2f;

    [Header("Ultimate Attack Settings")]
    public int ultDamage = 10;
    public float ultAttackRadius = 3.0f;

    [Header("General Settings")]
    public Transform attackPoint;
    public LayerMask enemyLayer;
    
    [Tooltip("Waktu tunggu sebelum bisa memulai combo baru setelah tebasan terakhir")]
    public float attackCooldown = 1.0f; 

    [Header("Visual Effects")]
    [Tooltip("Masukkan Animator dari objek Hit Effects (anak dari Player) ke sini")]
    public Animator hitEffectsAnim; 

    private float nextAttackTime;

    // Digunakan oleh IdleState & MoveState untuk mengecek apakah boleh memulai combo baru
    public bool CanAttack => Time.time >= nextAttackTime;

    // Flag pencegah double-hit dalam satu ayunan pedang yang sama
    [HideInInspector] public bool hasDealtDamageThisSwing;

    // 1. Pukulan Biasa (dipanggil oleh Animation Event atau FSM Fallback)
    public void Attack()
    {
        if (hasDealtDamageThisSwing) return;
        DealDamage(basicDamage, basicAttackRadius);
    }

    // 2. Pukulan Gunblade (dipanggil oleh Animation Event atau FSM Fallback)
    public void AttackGB()
    {
        if (hasDealtDamageThisSwing) return;
        DealDamage(gbDamage, gbAttackRadius);
    }

    // 3. Jurus Ultimate (dipanggil oleh Animation Event atau FSM Fallback)
    public void AttackUlt()
    {
        if (hasDealtDamageThisSwing) return;
        DealDamage(ultDamage, ultAttackRadius);
    }

    private void DealDamage(int damageAmount, float radius)
    {
        nextAttackTime = Time.time + attackCooldown;
        hasDealtDamageThisSwing = true; // Kunci agar tebasan ini tidak memicu damage ganda

        if (attackPoint == null) return;

        // Menggunakan OverlapCircleAll untuk area serang melingkar (AoE) agar bisa mengenai beberapa musuh sekaligus
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, radius, enemyLayer);

        foreach (Collider2D enemy in enemies)
        {
            // Mainkan animasi Hit Effect jika mengenai target
            if (hitEffectsAnim != null)
            {
                hitEffectsAnim.Play("HitFX");
            }

            Health enemyHealth = enemy.gameObject.GetComponent<Health>();
            
            if (enemyHealth != null)
            {
                // Mengirimkan koordinat Player ke musuh untuk kalkulasi knockback
                enemyHealth.ChangeHealth(-damageAmount, transform.position);
            }
        }
    }

    public void AttackAnimationFinished()
    {
        player.AttackAnimationFinished();
    }
}