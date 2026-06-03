using UnityEngine;

public abstract class SpellSO : ScriptableObject
{
    [Header("General")]
    public string spellName;
    public float cooldown;
    public Sprite icon; // Untuk UI nanti

    // Kontrak wajib: Setiap sihir spesifik harus punya cara merapal (cast)-nya masing-masing
    public abstract void Cast(Player player);
}