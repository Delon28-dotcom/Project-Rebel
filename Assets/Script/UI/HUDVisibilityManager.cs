using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Mengelola visibilitas HUD (HP Bar, Item/Spell UI, dsb.) berdasarkan scene yang sedang aktif.
/// Pasang script ini pada ROOT GameObject di scene Bootstrap (misalnya: objek "HUD" atau "Canvas").
/// 
/// Cara Pakai:
/// 1. Pasang script ini pada GameObject HUD di Bootstrap.
/// 2. Isi field "hudRoots" dengan semua GameObject HUD yang ingin disembunyikan
///    (misal: HealthBar, SpellPanel, ItemBar, dsb.)
/// 3. Tambahkan nama scene yang TIDAK boleh menampilkan HUD ke dalam list "hideHudInScenes".
/// </summary>
public class HUDVisibilityManager : MonoBehaviour
{
    [Header("HUD Root Objects")]
    [Tooltip("Daftar semua GameObject HUD yang akan disembunyikan/ditampilkan. " +
             "Tarik HP Bar, Spell UI, Item Bar, dsb. ke sini dari Bootstrap hierarchy.")]
    public GameObject[] hudRoots;

    [Header("Scene Blacklist (HUD Disembunyikan)")]
    [Tooltip("Nama-nama scene di mana HUD harus TIDAK TERLIHAT. Penulisan harus persis sama dengan nama scene di Build Settings.")]
    public string[] hideHudInScenes = new string[]
    {
        "MainMenu",
        "Scavanger",
        "2Scavanger 2",
        "Credits"
    };

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        // Evaluasi visibilitas HUD segera saat Bootstrap pertama kali dimuat
        EvaluateHUDVisibility(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Abaikan saat Bootstrap itu sendiri dimuat secara additif
        if (scene.name == "Bootstrap") return;

        EvaluateHUDVisibility(scene.name);
    }

    private void EvaluateHUDVisibility(string sceneName)
    {
        bool shouldShowHUD = !IsSceneBlacklisted(sceneName);
        SetHUDVisible(shouldShowHUD);

        Debug.Log($"[HUDVisibilityManager] Scene '{sceneName}' → HUD {(shouldShowHUD ? "DITAMPILKAN" : "DISEMBUNYIKAN")}");
    }

    private bool IsSceneBlacklisted(string sceneName)
    {
        foreach (string blacklistedScene in hideHudInScenes)
        {
            if (string.Equals(sceneName, blacklistedScene, System.StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    private void SetHUDVisible(bool visible)
    {
        if (hudRoots == null) return;

        foreach (GameObject hudRoot in hudRoots)
        {
            if (hudRoot != null)
            {
                hudRoot.SetActive(visible);
            }
        }
    }
}
