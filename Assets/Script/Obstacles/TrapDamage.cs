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
            int nilaiKerusakan = gunakanAngkaPositif ? damageAmount : -damageAmount;
            playerHealth.ChangeHealth(nilaiKerusakan, transform.position);
            cooldownTimer = damageCooldown;
        }

        // 2. KOREKSI LOGIKA MUTLAK: Beri gerbang pengaman status
        if (player != null && playerHealth != null)
        {
            // Ambil data dari komponen Health Anda. 
            // Catatan: Jika skrip Health.cs Anda menggunakan properti atau fungsi untuk cek darah, 
            // sesuaikan tulisan 'playerHealth.Health' di bawah dengan variabel darah di skrip Anda.
            if (playerHealth.health > 0)
            {
                // JIKA MASIH HIDUP: Silakan putar animasi hurt
                player.ChangeState(player.damagedState);
            }
            else
            {
                // JIKA DARAH <= 0: Biarkan skrip Health Anda yang memicu player.ChangeState(player.deadState)
                // JANGAN timpa lagi dengan damagedState di sini!
                Debug.Log("[Jebakan] Player telah binasa. Menyerahkan kendali kematian ke skrip Health.");
            }
        }
    }
}
}