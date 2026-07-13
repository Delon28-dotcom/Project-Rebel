using UnityEngine;

public class MainMenuBGM : MonoBehaviour
{
    [Header("BGM Settings")]
    [Tooltip("Klip audio yang akan diputar sebagai musik latar Main Menu")]
    public AudioClip mainMenuClip;

    [Range(0f, 1f)] public float volume = 0.5f;

    private AudioSource localSource;

    private void Start()
    {
        if (mainMenuClip == null)
        {
            Debug.LogWarning("[MainMenuBGM] Klip audio belum dimasukkan di Inspector!");
            return;
        }

        // Cek apakah BGMManager global aktif (jika dimulai dari Bootstrap scene)
        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.PlayClipWithFade(mainMenuClip);
            Debug.Log("[MainMenuBGM] Global BGMManager terdeteksi. Memutar musik via BGMManager.");
        }
        else
        {
            // Fallback jika di-play langsung dari scene MainMenu di Unity Editor
            localSource = gameObject.AddComponent<AudioSource>();
            localSource.clip = mainMenuClip;
            localSource.volume = volume;
            localSource.loop = true;
            localSource.playOnAwake = false;
            localSource.Play();
            Debug.Log("[MainMenuBGM] BGMManager tidak terdeteksi (Play langsung dari scene MainMenu). Memutar musik via AudioSource lokal.");
        }
    }
}
