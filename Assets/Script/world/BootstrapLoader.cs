using UnityEngine;
using UnityEngine.SceneManagement;

public static class BootstrapLoader
{
    private const string BOOTSTRAP_SCENE = "Bootstrap";
    private const string MAIN_MENU = "Main Menu";
    private static bool isBootstrapLoading = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        EnsureBootstrapLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        SceneManager.sceneLoaded += EnsureBootstrapLoaded;
    }

    private static void EnsureBootstrapLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == MAIN_MENU) return;

        // Cegah race condition saat multiple scenes dimuat additif di Editor sekaligus
        if (!SceneManager.GetSceneByName(BOOTSTRAP_SCENE).isLoaded && !isBootstrapLoading)
        {
            isBootstrapLoading = true;
            SceneManager.LoadSceneAsync(BOOTSTRAP_SCENE, LoadSceneMode.Additive);
        }
    }
}