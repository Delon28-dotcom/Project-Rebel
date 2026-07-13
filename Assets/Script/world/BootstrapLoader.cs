using UnityEngine;
using UnityEngine.SceneManagement;

public static class BootstrapLoader
{
    private const string BOOTSTRAP_SCENE = "Bootstrap";
    private const string MAIN_MENU = "MainMenu";
    private const string SCAVANGER_SCENE = "Scavanger"; // Pengecualian baru
    private const string SCAVANGER_2_SCENE = "2Scavanger 2";
    private static bool isBootstrapLoading = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        EnsureBootstrapLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        SceneManager.sceneLoaded += EnsureBootstrapLoaded;
    }

    private static void EnsureBootstrapLoaded(Scene scene, LoadSceneMode mode)
    {
        // Jangan load Bootstrap (Player & UI) jika kita berada di MainMenu ATAU Cutscene Scavanger
        if (scene.name == MAIN_MENU || scene.name == SCAVANGER_SCENE || scene.name == SCAVANGER_2_SCENE) return;

        // Cegah race condition saat multiple scenes dimuat additif di Editor sekaligus
        if (!SceneManager.GetSceneByName(BOOTSTRAP_SCENE).isLoaded && !isBootstrapLoading)
        {
            isBootstrapLoading = true;
            AsyncOperation op = SceneManager.LoadSceneAsync(BOOTSTRAP_SCENE, LoadSceneMode.Additive);
            op.completed += (AsyncOperation obj) => { isBootstrapLoading = false; };
        }
    }
}