using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Heal Spell")]
public class HealSpellSO : SpellSO
{
    [Header("Heal Settings")]
    public int healAmount = 20; 
    public GameObject healEffectPrefab;

    public override void Cast(Player player)
    {
        // 1. Cek apakah player memiliki komponen Health
        if (player.health != null)
        {
            // 2. KOREKSI MUTLAK: Tambahkan player.transform.position sebagai parameter kedua.
            // Ini diperlukan agar cocok dengan cetakan fungsi ChangeHealth(int, Vector2).
            player.health.ChangeHealth(healAmount, player.transform.position);

            // 3. Munculkan efek visual jika ada
            if (healEffectPrefab != null)
            {
                // MENGAMBIL TITIK TENGAH (Dada/Pinggang Karakter)
                Vector3 spawnPos = player.playerCollider.bounds.center;
                
                // Majukan ke Z = -1 agar selalu tampil di depan (tidak tertutup sprite lain)
                spawnPos.z = -1f;

                // Munculkan efeknya
                GameObject newEffect = Instantiate(healEffectPrefab, spawnPos, Quaternion.identity);
                
                // Hancurkan setelah 0.5 detik (Sesuaikan angka ini dengan durasi animasi Anda)
                Destroy(newEffect, 0.5f); 
            }
        }
    }
}