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
        // Mendeteksi pemain dalam radius lingkaran
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.chaseRange, config.targetLayer);
        
        if (hit != null) 
        {
            // Catatan Eksplorasi: Jika nanti Anda tidak ingin musuh melihat tembus pandang, 
            // Anda bisa menambahkan raycast dari enemy ke hit.transform.position 
            // untuk memastikan tidak ada config.wallLayer yang menghalangi di antara mereka.
            return hit.transform;
        }
        
        return null; 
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