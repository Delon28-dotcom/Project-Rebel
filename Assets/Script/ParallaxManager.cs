using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    private Transform camTransform;
    // ... (Variabel layer parallax, dll yang sudah ada sebelumnya)

    private void Awake()
    {
        ServiceLocator.Register(this);
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<ParallaxManager>();
    }

    // Sebelumnya bernama Start()
    public void Initialize(Transform cameraTransform)
    {
        camTransform = cameraTransform;
        // Inisialisasi layer parallax posisi di sini...
    }

    private void LateUpdate()
    {
        // Pencegahan error jika camTransform belum ditemukan saat awal game dimuat
        if (camTransform == null) return;

        // Logika Parallax kalian di bawah ini...
    }
}