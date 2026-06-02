using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    // Class untuk menyimpan data setiap layer parallax di Inspector
    [System.Serializable]
    public class ParallaxLayer
    {
        public Transform layer; // Menggunakan nama "layer" sesuai video [00:06:09]
        [Range(0f, 1f)]
        public float parallaxFactor;
    }

    public ParallaxLayer[] layers;
    public Transform camTransform;

    private Vector3 lastCameraPosition; // Diubah ke Vector3 sesuai video [00:05:08]

    void Start()
    {
        // Menyimpan posisi kamera di awal permainan
        lastCameraPosition = camTransform.position;
    }

    // Menggunakan LateUpdate agar dieksekusi SETELAH Cinemachine memindahkan kamera [00:04:34]
    void LateUpdate()
    {
        // Menghitung seberapa jauh kamera bergerak di frame ini (Delta)
        Vector3 cameraDelta = camTransform.position - lastCameraPosition;

        // Loop melalui setiap layer parallax yang ada di array
        foreach (ParallaxLayer pLayer in layers) // Di video menggunakan "layer" tapi diganti "pLayer" di sini agar tidak membingungkan karena nama transformnya juga "layer"
        {
            // Menghitung seberapa jauh layer ini harus bergerak berdasarkan parallaxFactor
            float moveX = cameraDelta.x * pLayer.parallaxFactor;
            float moveY = cameraDelta.y * pLayer.parallaxFactor;

            // Menerapkan pergerakan ke layer
            pLayer.layer.position += new Vector3(moveX, moveY, 0);
        }

        // Memperbarui lastCameraPosition untuk digunakan di frame berikutnya
        lastCameraPosition = camTransform.position;
    }
}