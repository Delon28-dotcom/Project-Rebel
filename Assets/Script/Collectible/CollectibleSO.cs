using UnityEngine;

public abstract class CollectibleSO : ScriptableObject
{
    [Header("Collectible Info")]
    public string itemName; // Menggantikan 'spellName'
    public Sprite icon;
    public Sprite itemSprite;

    // Fungsi abstrak yang HARUS dimiliki oleh semua item yang bisa dipungut
    public abstract void Collect(Player player);
}