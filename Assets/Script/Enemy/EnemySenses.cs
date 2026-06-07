using UnityEngine;

public class EnemySenses : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private EnemyConfig config;
    
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Transform attackPoint; // Titik pusat radar mendeteksi pemain

    public bool IsAtCliff() 
    {
        return !Physics2D.Raycast(groundCheck.position, Vector2.down, config.groundCheckDistance, config.groundLayer);
    }
    
    public bool IsHittingWall() 
    {
        return Physics2D.Raycast(wallCheck.position, Vector2.right * enemy.FacingDirection, config.wallCheckDistance, config.wallLayer);
    }

    // Fungsi baru: Mengecek apakah pemain ada di area jangkauan
    public Transform GetChaseTarget()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.chaseRange, config.targetLayer);
        
        if (hit != null) return hit.transform;
        
        return null; // Jika tidak ada pemain, kembalikan null
    }

    private void OnDrawGizmosSelected()
    {
        if (config == null || groundCheck == null || wallCheck == null || attackPoint == null) return;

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