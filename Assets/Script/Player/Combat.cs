using UnityEngine;

public class Combat : MonoBehaviour
{
    public Player player;

    [Header("Basic Attack Settings")]
    public int basicDamage = 2;
    public float basicAttackRadius = 0.8f;

    [Header("Gunblade Attack Settings")]
    public int gbDamage = 4;
    public float gb1AttackRadius = 1.2f;
    public float gb2AttackRadius = 1.4f;
    public float gb3AttackRadius = 1.6f;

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
    public void AttackGB(int step = 1)
    {
        if (hasDealtDamageThisSwing) return;
        
        float radius = gb1AttackRadius;
        if (step == 2) radius = gb2AttackRadius;
        else if (step == 3) radius = gb3AttackRadius;

        DealDamage(gbDamage, radius);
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

        // 1. Kalkulasi peluang Critical Hit berdasarkan Agility pemain (Episode 04)
        float critChance = 0f;
        ProgressionManager prog = ServiceLocator.Get<ProgressionManager>(false);
        if (prog != null)
        {
            critChance = Stats.CritChance(prog.baseAttributes);
        }

        bool isCrit = Random.Range(0f, 100f) < critChance;
        int finalDamage = damageAmount;

        if (isCrit)
        {
            finalDamage = Mathf.RoundToInt(damageAmount * 1.5f); // Damage kritis adalah 1.5x lipat
            Debug.Log("CRITICAL HIT! Deals " + finalDamage + " damage to enemies.");
        }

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
                enemyHealth.ChangeHealth(-finalDamage, transform.position);
            }
        }
    }

    public void AttackAnimationFinished()
    {
        player.AttackAnimationFinished();
    }
}