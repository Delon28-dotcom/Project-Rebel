using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro; // Penting untuk TextMeshPro

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Pengaturan Animasi Hover")]
    [Tooltip("Seberapa besar tombol membesar saat di-hover (1 = ukuran asli, 1.05 = tambah besar 5%)")]
    public float hoverScale = 1.05f; // Diperkecil agar tidak terlalu raksasa
    
    [Tooltip("Kecepatan efek membesar/mengecil dan perubahan warna")]
    public float kecepatanAnimasi = 15f;

    [Header("Pengaturan Warna Hover")]
    [Tooltip("Warna teks saat kursor berada di atasnya")]
    public Color hoverColor = new Color(1f, 0f, 0f, 1f); // Default Merah
    
    [Tooltip("Tarik komponen Text (TMP) ke sini jika ingin spesifik, atau biarkan kosong agar dicari otomatis")]
    public Graphic targetVisual;

    private Vector3 ukuranAsli;
    private Vector3 ukuranTarget;
    
    private Color warnaAsli;
    private Color warnaTarget;

    private void Start()
    {
        // Simpan ukuran asli
        ukuranAsli = transform.localScale;
        ukuranTarget = ukuranAsli;

        // Jika target visual kosong, kita prioritaskan mencari Teks (TextMeshPro) terlebih dahulu
        if (targetVisual == null)
        {
            targetVisual = GetComponentInChildren<TextMeshProUGUI>();
            
            // Jika benar-benar tidak ada teks, baru cari Image
            if (targetVisual == null) targetVisual = GetComponent<Image>();
        }

        // Simpan warna asli teks
        if (targetVisual != null)
        {
            warnaAsli = targetVisual.color;
            warnaTarget = warnaAsli;
        }
    }

    private void Update()
    {
        // Lerp ukuran (Smooth scale)
        transform.localScale = Vector3.Lerp(transform.localScale, ukuranTarget, Time.unscaledDeltaTime * kecepatanAnimasi);

        // Lerp warna (Smooth color transition)
        if (targetVisual != null)
        {
            targetVisual.color = Color.Lerp(targetVisual.color, warnaTarget, Time.unscaledDeltaTime * kecepatanAnimasi);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ukuranTarget = ukuranAsli * hoverScale;
        if (targetVisual != null) warnaTarget = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ukuranTarget = ukuranAsli;
        if (targetVisual != null) warnaTarget = warnaAsli;
    }
}
