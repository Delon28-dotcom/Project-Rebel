using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Nama Scene yang akan di-load saat tombol Play ditekan (misalnya: Level1)")]
    public string playSceneName = "level-1-1"; // Ganti dengan nama scene game kamu

    /// <summary>
    /// Dipanggil saat tombol Play ditekan.
    /// Pastikan scene yang dituju sudah ditambahkan ke File -> Build Settings.
    /// </summary>
    public void PlayGame()
    {
        Debug.Log($"Mulai Game: Memuat Scene '{playSceneName}'");
        
        // Memuat scene berdasarkan nama yang ditentukan di Inspector
        SceneManager.LoadScene(playSceneName);
    }

    /// <summary>
    /// Dipanggil saat tombol Quit ditekan.
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Keluar dari Game (Quit)");
        
        // Menutup aplikasi (bekerja saat game sudah di-build)
        Application.Quit();

#if UNITY_EDITOR
        // Menghentikan Play Mode saat sedang testing di dalam Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
