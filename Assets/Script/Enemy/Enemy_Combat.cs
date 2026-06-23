using UnityEngine;

public class Enemy_Combat : MonoBehaviour
{
    [SerializeField] private Transform attackPoint;

    private EnemyConfig config;
    private Enemy enemy;
    
    // Variabel baru untuk mencatat waktu pukulan terakhir
    private float lastAttackTime; 

    private void Start()
    {
        enemy = GetComponent<Enemy>();
        config = enemy.Config; 
    }

    // Fungsi baru untuk mengecek apakah musuh sudah boleh memukul lagi
    public bool CanMeleeAttack() => Time.time >= lastAttackTime + config.meleeCooldown;

    public void PerformMeleeAttack()
    {
        // 1. Catat waktu saat ini sebagai waktu pukulan terakhir
        lastAttackTime = Time.time;

        // 2. Deteksi pemain
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.meleeRange, config.targetLayer);

        if (!hit)
        {
            return;
        }

        Debug.Log("<color=orange>Pukulan mengenai: " + hit.name + "</color>");

        Health health = hit.GetComponentInChildren<Health>();
        if (health != null)
        {
            health.ChangeHealth(-config.meleeDamage, transform.position);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Enemy tempEnemy = GetComponent<Enemy>();
        if (tempEnemy != null && tempEnemy.Config != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, tempEnemy.Config.meleeRange);
        }
    }
}