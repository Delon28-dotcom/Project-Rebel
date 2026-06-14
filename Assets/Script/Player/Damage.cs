using UnityEngine;

public class Damage : MonoBehaviour
{
    [SerializeField] private Player player;
    public Health health;
    [Header("Knockback Settings")]
    public float knockbackForce = 20f;      // Pastikan ejaannya ini
    public float knockbackDuration = 0.2f;

    private void OnEnable()
    {
        health.OnDamaged += HandleDamage;
    }

    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage;
    }

    private void HandleDamage(Vector2 sourcePosition)
    {
        // Tentukan arah pentalan (jika posisi player > posisi sumber, terpental ke kanan)
        int knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;

        // Kirim data arah ke DamagedState
        player.damagedState.SetParameters(knockbackDir);
        
        // Pindahkan state ke DamagedState
        player.ChangeState(player.damagedState);
    }
}