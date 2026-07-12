using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("Health References")]
    [Tooltip("Tarik komponen Health dari Player ke sini")]
    public Health healthComponent;

    [Header("UI Elements")]
    [Tooltip("Tarik game object UI Slider ke sini")]
    public Slider healthSlider;
    
    [Tooltip("Tarik game object UI Text Legacy ke sini")]
    public Text healthText;

    private void OnEnable()
    {
        if (healthComponent != null)
        {
            // Subscribe ke event perubahan darah
            healthComponent.OnHealthChanged += UpdateHealthUI;
        }
    }

    private void OnDisable()
    {
        if (healthComponent != null)
        {
            // Unsubscribe agar mencegah kebocoran memori saat objek UI dinonaktifkan
            healthComponent.OnHealthChanged -= UpdateHealthUI;
        }
    }

    private void Start()
    {
        // Jalankan sinkronisasi awal saat game dimulai
        UpdateHealthUI();
    }

    public void UpdateHealthUI()
    {
        if (healthComponent == null) return;

        // 1. Perbarui nilai slider (bar) HUD
        if (healthSlider != null)
        {
            healthSlider.maxValue = healthComponent.maxHealth;
            healthSlider.value = healthComponent.health;
        }

        // 2. Perbarui tampilan teks (contoh: "80 / 100")
        if (healthText != null)
        {
            healthText.text = healthComponent.health + " / " + healthComponent.maxHealth;
        }
    }
}
