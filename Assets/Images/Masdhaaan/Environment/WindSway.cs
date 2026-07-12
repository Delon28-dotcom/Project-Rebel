using UnityEngine;

public class WindSway : MonoBehaviour
{
    [Header("Pengaturan Angin")]
    [Tooltip("Seberapa cepat angin bertiup")]
    public float speed = 2f; 
    
    [Tooltip("Seberapa jauh daun miring (dalam derajat)")]
    public float angle = 5f; 

    private Quaternion startRotation;

    void Start()
    {
        // Menyimpan posisi rotasi asli saat game baru dimulai
        startRotation = transform.rotation;
    }

    void Update()
    {
        // Menghitung ayunan bolak-balik dari -1 hingga 1, lalu dikali batas sudut
        float sway = Mathf.Sin(Time.time * speed) * angle;

        // Menerapkan rotasi murni pada sumbu Z
        transform.rotation = startRotation * Quaternion.Euler(0f, 0f, sway);
    }
}