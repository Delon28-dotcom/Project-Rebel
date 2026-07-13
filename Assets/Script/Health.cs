using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int health;
    public int maxHealth;

    // Event/Sinyal yang akan disiarkan saat mati
    public Action<Vector2> OnDeath;
    
    // KOREKSI MUTLAK: Tambahkan <Vector2> agar sinyal membawa data posisi penyerang!
    public Action<Vector2> OnDamaged;

    // Event delegasi baru untuk perubahan darah (untuk HUD Slider)
    public Action OnHealthChanged;

    [Header("Popup Settings")]
    public GameObject damagePopupPrefab;

    [Header("Invincibility Settings")]
    public bool isInvulnerable = false;

    void Start()
    {
        // Set darah penuh saat game dimulai
        health = maxHealth;
        OnHealthChanged?.Invoke();
    }

    // KOREKSI MUTLAK: Menerima data posisi penyerang (sourcePosition)
    public void ChangeHealth(int amount, Vector2 sourcePosition)
    {
        if (amount == 0) return;
        
        // JIKA SUDAH MATI, abaikan damage tambahan agar tidak memicu OnDeath berulang-ulang
        if (health <= 0 && amount < 0) return;

        if (amount < 0 && isInvulnerable) return; // Mengabaikan damage jika sedang kebal (invulnerable)

        health += amount;

        // Picu spawn popup jika prefab dipasang
        if (damagePopupPrefab != null)
        {
            // Spawn sedikit di atas kepala karakter (Y + 1f) agar tidak bertumbukan dengan sprite tubuh
            Vector3 spawnPos = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);
            GameObject popupObj = Instantiate(damagePopupPrefab, spawnPos, Quaternion.identity);
            DamagePopup popup = popupObj.GetComponent<DamagePopup>();
            if (popup != null)
            {
                popup.Setup(amount);
            }
        }

        // Mencegah overheal (darah melebihi batas maksimal)
        if (health > maxHealth)
        {
            health = maxHealth;
        }
        // Jika darah habis (mati)
        else if (health <= 0)
        {
            OnDeath?.Invoke(sourcePosition); // Pancarkan sinyal kematian beserta titik kordinat datangnya pukulan!
        }
        // Jika hanya terluka (damage masuk)
        else if (amount < 0)
        {
            // KOREKSI MUTLAK: Pancarkan sinyal beserta titik kordinat datangnya pukulan!
            OnDamaged?.Invoke(sourcePosition);
        }

        // Kabarkan perubahan darah ke HUD UI secara instan
        OnHealthChanged?.Invoke();
    }
}