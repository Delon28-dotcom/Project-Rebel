using UnityEngine;

public class Enemy_Damage : MonoBehaviour
{
    public Animator anim;
    public Health health;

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

    private void HandleDamage()
    {
        anim.SetTrigger("isHurt");
    }

    private void HandleDeath()
    {
        // Memulai animasi mati
        if (anim != null)
        {
            anim.SetTrigger("isDeath"); // Sudah disesuaikan dengan ejaan di Animator Anda
        }
    }

    // --- TAMBAHKAN FUNGSI INI KHUSUS UNTUK ANIMATION EVENT ---
    public void DestroySelf()
    {
        Destroy(gameObject); // Menghapus objek musuh ini secara permanen dari arena
    }
}