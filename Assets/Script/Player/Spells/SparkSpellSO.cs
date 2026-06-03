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
        Collider2D[] enemiesHit = Physics2D.OverlapCircleAll(player.transform.position, radius, enemyLayer);

        foreach (Collider2D enemyCollider in enemiesHit)
        {
            Health enemyHealth = enemyCollider.GetComponent<Health>();
            
            if (enemyHealth != null)
            {
                enemyHealth.ChangeHealth(-damage);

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