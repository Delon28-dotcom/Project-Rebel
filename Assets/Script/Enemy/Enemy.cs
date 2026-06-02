using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Animator anim;
    public Health health;

    // Menghubungkan (subscribe) ke event OnDamaged saat objek aktif
    private void OnEnable()
    {
        health.OnDamaged += HandleDamage;
    }

    // Memutuskan hubungan (unsubscribe) untuk mencegah memory leak
    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage;
    }

    // Fungsi yang akan dijalankan otomatis saat health.OnDamaged terpanggil
    private void HandleDamage()
    {
        // Disesuaikan dengan parameter Animator milik Anda
        anim.SetTrigger("isHurt");
    }
}