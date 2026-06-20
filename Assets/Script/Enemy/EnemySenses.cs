using UnityEngine;

public class EnemySenses : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private EnemyConfig config;
    
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Transform attackPoint; 

    public bool IsAtCliff() 
    {
        return !Physics2D.Raycast(groundCheck.position, Vector2.down, config.groundCheckDistance, config.groundLayer);
    }
    
    public bool IsHittingWall() 
    {
        return Physics2D.Raycast(wallCheck.position, Vector2.right * enemy.FacingDirection, config.wallCheckDistance, config.wallLayer);
    }

    public Transform GetChaseTarget()
    {
        // 1. Mendeteksi pemain dalam radius lingkaran
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.chaseRange, config.targetLayer);
        
        // 2. KOREKSI MUTLAK: Jika radar kosong, langsung hentikan fungsi dengan aman
        if (hit == null) 
        {
            return null;
        }

        // 3. Jika radar menangkap sesuatu, ambil komponen Player-nya
        Player player = hit.GetComponent<Player>();
        
        // 4. Pastikan objek tersebut benar-benar pemain, lalu cek apakah dia sudah mati
        if (player != null && player.CurrentState == player.deathState) 
        {
            // Jika pemain sudah mati, abaikan (kembalikan null agar musuh berhenti mengejar mayat)
            return null;
        }
        
        // 5. Jika lolos semua pengecekan (pemain ada dan masih hidup), kembalikan posisinya!
        return hit.transform;
    }

    private void OnDrawGizmosSelected()
    {
        // KOREKSI: Tambahkan pengecekan enemy == null agar editor tidak error 
        // saat referensi belum di-assign.
        if (enemy == null || config == null || groundCheck == null || wallCheck == null || attackPoint == null) return;

        // Gizmo Tebing & Tembok
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + (Vector3.down * config.groundCheckDistance));

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(wallCheck.position, wallCheck.position + (Vector3.right * enemy.FacingDirection * config.wallCheckDistance));

        // Gizmo Jangkauan Mengejar Pemain (Lingkaran Merah)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, config.chaseRange);
    }
}