using UnityEngine;
using UnityEngine.SceneManagement;

public static class BootstrapLoader
{
    private const string BOOTSTRAP_SCENE = "Bootstrap";
    private const string MAIN_MENU = "MainMenu";
    private const string SCAVANGER_SCENE = "Scavanger"; // Pengecualian baru
    private static bool isBootstrapLoading = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        EnsureBootstrapLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        SceneManager.sceneLoaded += EnsureBootstrapLoaded;
    }

    private static void EnsureBootstrapLoaded(Scene scene, LoadSceneMode mode)
    {
        // Jangan load Bootstrap jika kita berada di MainMenu ATAU Scavanger
        if (scene.name == MAIN_MENU || scene.name == SCAVANGER_SCENE) return;

        // Cegah race condition saat multiple scenes dimuat additif di Editor sekaligus
        if (!SceneManager.GetSceneByName(BOOTSTRAP_SCENE).isLoaded && !isBootstrapLoading)
        {
            isBootstrapLoading = true;
            SceneManager.LoadSceneAsync(BOOTSTRAP_SCENE, LoadSceneMode.Additive);
        }
    }
}