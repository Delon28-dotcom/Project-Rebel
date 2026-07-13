using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Unity.Cinemachine;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("UI References")]
    [Tooltip("Masukkan komponen Image berwana merah berukuran full screen")]
    public Image redScreenOverlay;
    
    [Tooltip("Masukkan Game Object yang berisi Teks Game Over")]
    public GameObject gameOverText;
    
    [Tooltip("Masukkan Game Object yang berisi Tombol (Restart, Menu)")]
    public GameObject gameOverButtons;
    
    [Tooltip("Masukkan UI lain (seperti HealthHUD atau SpellHotbar) yang ingin dihilangkan saat mati")]
    public GameObject[] uiElementsToHide;

    [Header("Cinematic Settings")]
    public float targetCameraZoom = 2.5f;
    public float zoomSpeed = 2f;
    public float redScreenFadeSpeed = 0.5f;
    public float delayBeforeButtons = 1.5f; // Jeda sebelum tombol muncul
    public string uiSortingLayer = "Default"; 
    public int uiSortingOrder = 900;

    private CinemachineCamera vcam;
    private bool isZooming = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (redScreenOverlay != null)
        {
            Color c = redScreenOverlay.color;
            c.a = 0f;
            redScreenOverlay.color = c;
            redScreenOverlay.gameObject.SetActive(false);
        }

        if (gameOverText != null) gameOverText.SetActive(false);
        if (gameOverButtons != null) gameOverButtons.SetActive(false);
    }

    private void Update()
    {
        if (isZooming && vcam != null)
        {
            vcam.Lens.OrthographicSize = Mathf.Lerp(vcam.Lens.OrthographicSize, targetCameraZoom, Time.deltaTime * zoomSpeed);
        }
    }

    public void StartCameraZoom()
    {
        // Sembunyikan UI HUD saat mulai mati
        foreach (GameObject ui in uiElementsToHide)
        {
            if (ui != null) ui.SetActive(false);
        }

        CameraManager cm = ServiceLocator.Get<CameraManager>(false);
        if (cm != null && cm.VCam != null)
        {
            vcam = cm.VCam;
            isZooming = true;
        }
    }

    private Player deadPlayer;

    public void StartRedScreenSequence(Player player)
    {
        deadPlayer = player;
        StartCoroutine(RedScreenRoutine(player));
    }

    private IEnumerator RedScreenRoutine(Player player)
    {
        if (player != null)
        {
            // Cari SEMUA SpriteRenderer di karakter (termasuk anak/senjata)
            SpriteRenderer[] renderers = player.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sr in renderers)
            {
                sr.color = Color.black; 
                sr.sortingLayerName = uiSortingLayer; 
                sr.sortingOrder = uiSortingOrder;
            }
        }

        if (redScreenOverlay != null)
        {
            redScreenOverlay.gameObject.SetActive(true);
            Color c = redScreenOverlay.color;
            
            while (c.a < 1f)
            {
                c.a += Time.deltaTime * redScreenFadeSpeed;
                redScreenOverlay.color = c;
                yield return null;
            }
        }

        // Tampilkan teks Game Over terlebih dahulu
        if (gameOverText != null)
        {
            gameOverText.SetActive(true);
        }
        
        // Tunggu beberapa saat
        yield return new WaitForSeconds(delayBeforeButtons);
        
        // Tampilkan tombol-tombol
        if (gameOverButtons != null)
        {
            gameOverButtons.SetActive(true);
        }
    }

    public void ResetCameraZoom()
    {
        isZooming = false;
        CameraManager cm = ServiceLocator.Get<CameraManager>(false);
        if (cm != null && cm.VCam != null)
        {
            cm.VCam.Lens.OrthographicSize = 5f; // Kembalikan ke ukuran normal
        }
        else if (vcam != null)
        {
            vcam.Lens.OrthographicSize = 5f;
        }
    }

    // Panggil fungsi ini dari OnClick() di tombol Restart
    public void RestartGame()
    {
        Time.timeScale = 1f;
        ResetCameraZoom();

        // Coba respawn menggunakan PlayerRespawnManager yang cerdas
        if (PlayerRespawnManager.Instance != null && deadPlayer != null)
        {
            PlayerRespawnManager.Instance.RespawnPlayer(deadPlayer);
        }
        else
        {
            // Fallback lama jika berjalan mandiri tanpa Bootstrap
            string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name; 
            string sceneToLoad = currentScene;

            string lower = currentScene.ToLower();
            if (lower.StartsWith("level"))
            {
                int lastDash = currentScene.LastIndexOf('-');
                if (lastDash > 0)
                {
                    sceneToLoad = currentScene.Substring(0, lastDash) + "-1";
                }
            }

            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneToLoad);
        }
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;

        // Reset Zoom Kamera juga saat kembali ke menu
        if (vcam != null)
        {
            vcam.Lens.OrthographicSize = 5f;
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); 
    }
}
