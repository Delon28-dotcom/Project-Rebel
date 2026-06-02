using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int health;
    public int maxHealth;

    // Event/Sinyal yang akan disiarkan saat terluka atau mati
    public Action OnDeath;
    public Action OnDamaged;

    void Start()
    {
        // Set darah penuh saat game dimulai
        health = maxHealth;
    }

    public void ChangeHealth(int amount)
    {
        health += amount;

        // Mencegah overheal (darah melebihi batas maksimal)
        if (health > maxHealth)
        {
            health = maxHealth;
        }
        // Jika darah habis (mati)
        else if (health <= 0)
        {
            OnDeath?.Invoke(); // Tanda tanya mencegah error jika tidak ada yang "mendengarkan" event ini
        }
        // Jika hanya terluka (damage masuk)
        else if (amount < 0)
        {
            OnDamaged?.Invoke();
        }
    }
}