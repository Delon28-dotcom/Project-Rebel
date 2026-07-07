using UnityEngine;

public class WaterTrapDamage : MonoBehaviour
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
            // SOLUSI MUTLAK: Mencari komponen Health yang berada di dalam objek anak (Sprites)
            Health playerHealth = other.GetComponentInChildren<Health>();
            
            Player player = other.GetComponent<Player>();
            if (player == null)
            {
                player = other.GetComponentInParent<Player>();
            }

            if (playerHealth != null)
            {
                int nilaiKerusakan = gunakanAngkaPositif ? damageAmount : -damageAmount;
                
                // Sekarang fungsi ini dijamin terpanggil karena referensinya berhasil ditemukan
                playerHealth.ChangeHealth(nilaiKerusakan, transform.position);
                
                cooldownTimer = damageCooldown;
            }
            else
            {
                Debug.LogWarning("[WaterTrap] GAGAL: Objek Player terdeteksi, tetapi skrip 'Health' di dalam objek Sprites tetap tidak ditemukan!");
            }

            if (player != null)
            {
                player.ChangeState(player.damagedState);
            }
        }
    }
}