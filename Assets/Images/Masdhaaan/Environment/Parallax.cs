using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Header("Pengaturan Kecepatan X (Kiri-Kanan)")]
    [Range(0f, 1f)]
    public float parallaxEffectX; 

    [Header("Pengaturan Kecepatan Y (Atas-Bawah)")]
    [Range(0f, 1f)]
    public float parallaxEffectY; 

    private GameObject cam;
    private float startPosX, startPosY;

    void Start()
    {
        if (Camera.main != null) cam = Camera.main.gameObject;

        // Simpan posisi asli gambar saat game dimulai
        startPosX = transform.position.x;
        startPosY = transform.position.y;
    }

    void FixedUpdate() 
    {
        if (cam == null) return; 
        
        // Kalkulasi jarak untuk X dan Y
        float distX = cam.transform.position.x * parallaxEffectX;
        float distY = cam.transform.position.y * parallaxEffectY;

        // Terapkan posisi baru
        transform.position = new Vector3(startPosX + distX, startPosY + distY, transform.position.z);
    }
}