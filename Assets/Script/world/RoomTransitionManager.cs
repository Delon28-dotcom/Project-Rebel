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
        // Dipanggil saat game pertama kali dimulai dari Main Menu
        // Mengirimkan string kosong agar sistem tahu ini adalah initial load
        EnterRoom("", "");
    }

    public void EnterRoom(string sceneName, string spawnID)
    {
        StartCoroutine(Transition(sceneName, spawnID));
    }

    private IEnumerator Transition(string sceneName, string spawnID)
    {
        // Cek apakah ini pertama kalinya game dimuat (sceneName kosong dari Start)
        bool isFirstLoad = string.IsNullOrEmpty(sceneName);

        // 1. Fade ke warna hitam hanya jika BUKAN loading pertama
        if (!isFirstLoad)
        {
            yield return screenFader.Fade(0f, 1f, 0.5f);
        }

        // Unload ruangan lama (jika ada)
        if (!string.IsNullOrEmpty(currentRoom))
        {
            yield return SceneManager.UnloadSceneAsync(currentRoom);
        }

        // Load ruangan baru jika sceneName tidak kosong
        if (!isFirstLoad)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            
            Scene newScene = SceneManager.GetSceneByName(sceneName);
            if (newScene.IsValid())
            {
                SceneManager.SetActiveScene(newScene);
            }
        }

        // Simpan nama scene yang sedang aktif saat ini
        currentRoom = SceneManager.GetActiveScene().name;
        
        // 2. Logika Penyiapan Ruangan, Kamera, dan Parallax
        if (isFirstLoad)
        {
            // Jika ini pertama kali game dimuat (dari Main Menu), 
            // JANGAN panggil SetupRoom agar posisi player di Bootstrap tidak berpindah
            // dan biarkan screenFader diam (tidak fade in/out)
            SetupCameraConfiner();
            ResetParallax();
        }
        else
        {
            // Jika ini transisi antarpintu saat bermain normal, jalankan seluruh urutannya
            SetupRoom(spawnID);
            SetupCameraConfiner();
            ResetParallax();

            // Beri jeda sebentar agar posisi kamera sinkron dengan player yang baru pindah, 
            // lalu jalankan efek Fade dari hitam kembali menjadi terang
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