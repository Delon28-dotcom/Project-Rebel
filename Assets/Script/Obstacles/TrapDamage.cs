using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    [Header("Pengaturan Kerusakan")]
    [SerializeField] private int damageAmount = 5;
    [SerializeField] private bool gunakanAngkaPositif = false;
    [SerializeField] private float damageCooldown = 0.6f;
    
    private float cooldownTimer;

    private void Update()
    {
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ApplyHazardDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        ApplyHazardDamage(other);
    }

    private void ApplyHazardDamage(Collider2D other)
    {
        if (cooldownTimer > 0) return;

        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponentInChildren<Health>();
            
            Player player = other.GetComponent<Player>();
            if (player == null)
            {
                player = other.GetComponentInParent<Player>();
            }

            // 1. Eksekusi pengurangan darah terlebih dahulu
            if (playerHealth != null)
            {
                if (player != null)
                {
                    player.isKnockbackDisabled = true;
                }
                int nilaiKerusakan = gunakanAngkaPositif ? damageAmount : -damageAmount;
                playerHealth.ChangeHealth(nilaiKerusakan, transform.position);
                cooldownTimer = damageCooldown;
            }

            // 2. KOREKSI LOGIKA MUTLAK: Beri gerbang pengaman status
            if (player != null && playerHealth != null)
            {
                if (playerHealth.health > 0)
                {
                    // JIKA MASIH HIDUP: Silakan putar animasi hurt
                    player.ChangeState(player.damagedState);
                }
                else
                {
                    Debug.Log("[Jebakan] Player telah binasa. Menyerahkan kendali kematian ke skrip Health.");
                }
            }
        }
        else
        {
            // Cek apakah ini enemy
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy == null)
            {
                enemy = other.GetComponentInParent<Enemy>();
            }

            if (enemy != null)
            {
                Health enemyHealth = enemy.GetComponentInChildren<Health>();
                if (enemyHealth == null)
                {
                    enemyHealth = enemy.GetComponent<Health>();
                }

                if (enemyHealth != null && enemyHealth.health > 0)
                {
                    // Jika musuh terkena trap, langsung binasa seketika
                    enemyHealth.ChangeHealth(-enemyHealth.health, transform.position);
                    cooldownTimer = damageCooldown;
                }
            }
        }
    }
}