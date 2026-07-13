using UnityEngine;
using UnityEngine.InputSystem; // Tambahan wajib untuk New Input System

public class MainMenuParallax : MonoBehaviour
{
    [Header("Efek Parallax Mouse (Hover)")]
    [Tooltip("Batas maksimal objek bergeser ke Kiri/Kanan saat mouse bergerak (contoh: 15)")]
    [Range(0f, 50f)] public float batasMaksimalX = 15f; 
    
    [Tooltip("Batas maksimal objek bergeser ke Atas/Bawah saat mouse bergerak (contoh: 10)")]
    [Range(0f, 50f)] public float batasMaksimalY = 10f; 
    
    [Tooltip("Kecepatan pergerakan (semakin besar semakin instan, semakin kecil semakin mulus/berat)")]
    [Range(1f, 15f)] public float kecepatanSmooth = 5f; 

    private Vector3 posisiAwalLocal;
    private Vector2 currentHoverOffset;

    void Start()
    {
        posisiAwalLocal = transform.localPosition;
        currentHoverOffset = Vector2.zero;
    }

    void Update()
    {
        // 1. Dapatkan posisi kursor dari New Input System
        Vector2 mousePos = Vector2.zero;
        if (Mouse.current != null)
        {
            mousePos = Mouse.current.position.ReadValue();
        }

        // Konversi ke skala -1 sampai 1 dari tengah layar
        float mouseX = (mousePos.x / Screen.width) * 2f - 1f;
        float mouseY = (mousePos.y / Screen.height) * 2f - 1f;
        
        // 2. Kunci agar posisi kursor tidak melebihi batas layar
        mouseX = Mathf.Clamp(mouseX, -1f, 1f);
        mouseY = Mathf.Clamp(mouseY, -1f, 1f);

        // 3. Hitung target posisi baru
        Vector2 targetHover = new Vector2(mouseX * -batasMaksimalX, mouseY * -batasMaksimalY);

        // 4. Pergerakan mulus menuju target (Lerp)
        currentHoverOffset = Vector2.Lerp(currentHoverOffset, targetHover, Time.unscaledDeltaTime * kecepatanSmooth);

        // 5. Terapkan posisi akhir
        transform.localPosition = new Vector3(
            posisiAwalLocal.x + currentHoverOffset.x, 
            posisiAwalLocal.y + currentHoverOffset.y, 
            posisiAwalLocal.z
        );
    }
}
