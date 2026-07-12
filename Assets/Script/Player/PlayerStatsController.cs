using UnityEngine;

public class PlayerStatsController : MonoBehaviour
{
    private Player player;
    private Health health;
    private Combat combat;
    private ProgressionManager progressionManager;

    private void Awake()
    {
        player = GetComponent<Player>();
        
        // Dapatkan komponen Health & Combat pada Player
        health = GetComponentInChildren<Health>();
        if (health == null)
        {
            health = GetComponent<Health>();
        }

        combat = GetComponentInChildren<Combat>();
        if (combat == null)
        {
            combat = GetComponent<Combat>();
        }
    }

    private void Start()
    {
        // Hubungkan ke ProgressionManager di ServiceLocator
        progressionManager = ServiceLocator.Get<ProgressionManager>(false);
        if (progressionManager != null)
        {
            progressionManager.OnAttributesConfirmed += UpdatePlayerStats;
        }

        UpdatePlayerStats();
    }

    private void OnDestroy()
    {
        if (progressionManager != null)
        {
            progressionManager.OnAttributesConfirmed -= UpdatePlayerStats;
        }
    }

    public void UpdatePlayerStats()
    {
        if (progressionManager == null)
        {
            progressionManager = ServiceLocator.Get<ProgressionManager>(false);
            if (progressionManager == null) return;
        }

        Attributes attrs = progressionManager.baseAttributes;

        // 1. UPDATE MAX HEALTH (Vitality)
        if (health != null)
        {
            int oldMaxHealth = health.maxHealth;
            int newMaxHealth = Stats.MaxHealth(attrs);

            // Jika max health bertambah, pulihkan darah player sebesar selisih kenaikannya (Nightrun Studio)
            int healthDiff = newMaxHealth - oldMaxHealth;
            if (healthDiff > 0 && health.health > 0)
            {
                health.health += healthDiff;
            }

            health.maxHealth = newMaxHealth;

            // Batasi agar darah saat ini tidak melebihi max health baru
            if (health.health > health.maxHealth)
            {
                health.health = health.maxHealth;
            }

            // Hubungi HUD UI untuk update slider & teks darah
            health.OnHealthChanged?.Invoke();
        }

        // 2. UPDATE ATTACK DAMAGE (Power)
        if (combat != null)
        {
            int baseDamage = Stats.AttackDamage(attrs);
            
            // Set damage basic combo
            combat.basicDamage = baseDamage;

            // Set damage Heavy / Guard Break combo (2x lipat damage basic)
            combat.gbDamage = baseDamage * 2;
        }
    }
}
