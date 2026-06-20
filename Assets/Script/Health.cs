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

    void Start()
    {
        // Set darah penuh saat game dimulai
        health = maxHealth;
    }

    // KOREKSI MUTLAK: Menerima data posisi penyerang (sourcePosition)
    public void ChangeHealth(int amount, Vector2 sourcePosition)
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
            OnDeath?.Invoke(sourcePosition); // Pancarkan sinyal kematian beserta titik kordinat datangnya pukulan!
        }
        // Jika hanya terluka (damage masuk)
        else if (amount < 0)
        {
            // KOREKSI MUTLAK: Pancarkan sinyal beserta titik kordinat datangnya pukulan!
            OnDamaged?.Invoke(sourcePosition);
        }
    }
}