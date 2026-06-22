using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ditambahkan untuk memanipulasi Scene

public class SceneTransition : MonoBehaviour
{
    [Header("Pengaturan Scene")]
    [Tooltip("Ketik nama scene tujuan persis seperti nama file-nya (huruf besar/kecil berpengaruh)")]
    public string sceneToLoad;

    // Fungsi ini otomatis terpanggil saat ada objek yang masuk ke area Trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Pastikan yang menyentuh area ini hanya Player (bukan musuh atau item)
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Pemain memasuki area transisi. Memuat scene: " + sceneToLoad);
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}