using UnityEngine;
using UnityEngine.EventSystems; // Penting untuk mendeteksi kursor mouse

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Pengaturan Animasi Hover")]
    [Tooltip("Seberapa besar tombol membesar saat di-hover (1 = ukuran asli, 1.1 = tambah besar 10%)")]
    public float hoverScale = 1.15f;
    
    [Tooltip("Kecepatan efek membesar/mengecil")]
    public float kecepatanAnimasi = 15f;

    private Vector3 ukuranAsli;
    private Vector3 ukuranTarget;

    private void Start()
    {
        // Simpan ukuran asli tombol saat game dimulai
        ukuranAsli = transform.localScale;
        ukuranTarget = ukuranAsli;
    }

    private void Update()
    {
        // Lerp membuat perubahan ukuran menjadi halus (smooth transition)
        transform.localScale = Vector3.Lerp(transform.localScale, ukuranTarget, Time.unscaledDeltaTime * kecepatanAnimasi);
    }

    // Dipanggil saat mouse MASUK ke area tombol
    public void OnPointerEnter(PointerEventData eventData)
    {
        ukuranTarget = ukuranAsli * hoverScale;
    }

    // Dipanggil saat mouse KELUAR dari area tombol
    public void OnPointerExit(PointerEventData eventData)
    {
        ukuranTarget = ukuranAsli;
    }
}
