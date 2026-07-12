using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Spark Spell")]
public class SparkSpellSO : SpellSO
{
    [Header("Spark Settings")]
    public int damage = 3;
    public float radius = 5f;
    public LayerMask enemyLayer;
    public GameObject sparkEffectPrefab;

    public override void Cast(Player player)
    {
        // 1. Hitung damage sihir dinamis berdasarkan stat Power (Spell Damage) pemain (Episode 04)
        int finalDamage = damage;
        ProgressionManager prog = ServiceLocator.Get<ProgressionManager>(false);
        if (prog != null)
        {
            finalDamage = Stats.SpellDamage(prog.baseAttributes);
        }

        // Mendapatkan semua musuh dalam jangkauan
        Collider2D[] enemiesHit = Physics2D.OverlapCircleAll(player.transform.position, radius, enemyLayer);

        foreach (Collider2D enemyCollider in enemiesHit)
        {
            Health enemyHealth = enemyCollider.GetComponent<Health>();
            
            if (enemyHealth != null)
            {
                // KOREKSI MUTLAK: Tambahkan posisi pemain sebagai titik pusat serangan!
                // Ini akan dibaca oleh musuh untuk menentukan arah pentalan (knockback) mereka.
                enemyHealth.ChangeHealth(-finalDamage, player.transform.position);

                if (sparkEffectPrefab != null)
                {
                    // Perbaikan Z-Order agar petir muncul di depan
                    Vector3 spawnPos = enemyCollider.bounds.center;
                    spawnPos.z = -1f; 

                    GameObject newEffect = Instantiate(sparkEffectPrefab, spawnPos, Quaternion.identity);
                    
                    // Waktu hancur 0.5f agar tidak freeze (sesuaikan dengan panjang animasi Anda)
                    Destroy(newEffect, 0.5f);
                }
            }
        }
    }
}