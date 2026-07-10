using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransitionManager : MonoBehaviour
{
    [SerializeField] private SceneFader screenFader;
    [SerializeField] private CameraManager cameraManager;
    private string currentRoom = "";

    private void Awake()
    {
        ServiceLocator.Register(this);
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<RoomTransitionManager>();
    }

    private void Start()
    {
        EnterRoom("", "");
    }

    public void EnterRoom(string sceneName, string spawnID)
    {
        StartCoroutine(Transition(sceneName, spawnID));
    }

    private IEnumerator Transition(string sceneName, string spawnID)
    {
        bool isFirstLoad = string.IsNullOrEmpty(sceneName);

        // 1. Fade ke warna hitam
        if (!isFirstLoad)
        {
            yield return screenFader.Fade(0f, 1f, 0.5f);
        }

        // 2. Unload ruangan lama 
        // KOREKSI MUTLAK: Tambahkan pengaman agar Bootstrap TIDAK PERNAH di-unload!
        if (!string.IsNullOrEmpty(currentRoom) && currentRoom != "Bootstrap")
        {
            yield return SceneManager.UnloadSceneAsync(currentRoom);
        }

        // 3. Load ruangan baru
        if (!isFirstLoad)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            
            Scene newScene = SceneManager.GetSceneByName(sceneName);
            if (newScene.IsValid())
            {
                SceneManager.SetActiveScene(newScene);
                // KOREKSI: Catat nama scene baru secara manual, jangan gunakan GetActiveScene()
                currentRoom = sceneName; 
            }
        }
        else
        {
            // KOREKSI MUTLAK UNTUK FIRST LOAD:
            // Cari tahu map apa yang sedang terbuka bersama Bootstrap di Editor (misal: level-1-1)
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (s.name != "Bootstrap")
                {
                    currentRoom = s.name; // Catat level tersebut sebagai ruangan saat ini
                    SceneManager.SetActiveScene(s);
                    break;
                }
            }
        }

        // 4. Logika Penyiapan Kamera dan Player
        if (isFirstLoad)
        {
            SetupCameraConfiner();
            ResetParallax();
        }
        else
        {
            SetupRoom(spawnID);
            SetupCameraConfiner();
            ResetParallax();

            yield return new WaitForSeconds(0.25f);
            yield return screenFader.Fade(1f, 0f, 1f);
        }
    }

    private void SetupRoom(string spawnID)
    {
        SpawnPoint[] spawns = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
        SpawnPoint spawnToUse = spawns.Length > 0 ? spawns[0] : null;

        if (!string.IsNullOrEmpty(spawnID))
        {
            foreach (SpawnPoint spawn in spawns)
            {
                if (spawn.spawnID == spawnID)
                {
                    spawnToUse = spawn;
                    break;
                }
            }
        }

        if (spawnToUse != null)
        {
            transform.position = spawnToUse.transform.position;
        }
    }

    private void SetupCameraConfiner()
    {
        CameraConfinerProvider provider = ServiceLocator.Get<CameraConfinerProvider>(false);
        if (provider != null)
        {
            cameraManager.SetConfiner(provider.confiner);
        }
    }

    private void ResetParallax()
    {
        ParallaxManager parallax = ServiceLocator.Get<ParallaxManager>(false);
        if (parallax != null)
        {
            parallax.Initialize(cameraManager.camTransform);
        }
    }
}