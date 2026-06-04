using UnityEngine;

// SEKARANG INHERIT DARI CollectibleSO, BUKAN ScriptableObject
public abstract class SpellSO : CollectibleSO
{
    [Header("General Spell Settings")]
    public float cooldown;
    // Variabel 'icon' dan 'name' sudah otomatis diwariskan dari CollectibleSO

    // Kita jalankan fungsi Collect dari kakeknya (CollectibleSO)
    public override void Collect(Player player)
    {
        if (player.magic != null)
        {
            // Beritahu sistem Magic untuk mempelajari sihir ini
            player.magic.LearnSpell(this);
        }
    }

    // Kontrak wajib khusus sihir
    public abstract void Cast(Player player);
}