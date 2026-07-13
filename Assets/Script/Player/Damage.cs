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
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage;
        health.OnDeath -= HandleDeath;
    }

    private void HandleDamage(Vector2 sourcePosition)
    {
        int knockbackDir = 0;
        // Tentukan arah pentalan (jika posisi player > posisi sumber, terpental ke kanan)
        knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;

        // Kirim data arah ke DamagedState
        player.damagedState.SetParameters(knockbackDir);
        
        // Pindahkan state ke DamagedState
        player.ChangeState(player.damagedState);
    }

    void HandleDeath(Vector2 sourcePosition)
    {
        // JIKA SUDAH DI STATE MATI, jangan ulangi lagi
        if (player.CurrentState == player.deathState) return;

        int knockbackDir = 0;
        // Tentukan arah pentalan (jika posisi player > posisi sumber, terpental ke kanan)
        knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;

        // Kirim data arah ke DamagedState
        player.deathState.SetParameters(knockbackDir);
        // Pindahkan state ke DeathState
        player.ChangeState(player.deathState);
    }
}