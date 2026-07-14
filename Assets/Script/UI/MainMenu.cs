using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Nama Scene yang akan di-load saat tombol Play ditekan")]
    public string playSceneName = "level-1-1"; 

    [Header("Cinematic Transition Settings")]
    [Tooltip("Objek Karakter Sierra yang ada di dalam Menu")]
    public Transform sierraCharacter;
    
    [Tooltip("Animator karakter Sierra")]
    public Animator sierraAnimator;
    
    [Tooltip("Nama 'State' animasi jalan di dalam Animator (Ketik persis nama klip animasinya, contoh: 'Walk')")]
    public string walkAnimationName = "Walk";

    [Tooltip("Kecepatan Sierra berjalan")]
    public float walkSpeed = 3f;
    
    [Tooltip("Arah jalan Sierra (-1 untuk ke kiri, 1 untuk ke kanan)")]
    public float walkDirection = -1f;

    [Tooltip("Kamera utama di scene MainMenu")]
    public Camera mainCamera;
    
    [Tooltip("Seberapa dekat kamera akan zoom (semakin kecil nilainya, semakin dekat)")]
    public float targetZoomSize = 3f;

    [Tooltip("Durasi transisi efek ini sebelum akhirnya pindah scene (dalam detik)")]
    public float transitionDuration = 2.5f;

    [Tooltip("Canvas Utama untuk disembunyikan agar bersih saat transisi (Tarik Canvas ke sini)")]
    public GameObject uiCanvas;

    private bool isTransitioning = false;

    private void Start()
    {
        // Otomatis cari dan pilih elemen UI pertama (tombol Play) agar gamepad bisa langsung mengontrol
        UnityEngine.UI.Selectable firstSelectable = GetComponentInChildren<UnityEngine.UI.Selectable>();
        if (firstSelectable == null)
        {
            firstSelectable = FindFirstObjectByType<UnityEngine.UI.Selectable>();
        }

        if (firstSelectable != null)
        {
            StartCoroutine(SelectFirstSelectableRoutine(firstSelectable));
        }
    }

    private IEnumerator SelectFirstSelectableRoutine(UnityEngine.UI.Selectable selectable)
    {
        // Tunggu 1 frame agar EventSystem terinisialisasi penuh
        yield return null;
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(selectable.gameObject);
        }
    }

    public void PlayGame()
    {
        if (isTransitioning) return; 
        StartCoroutine(PlayTransitionRoutine());
    }

    private IEnumerator PlayTransitionRoutine()
    {
        isTransitioning = true;

        // 1. Sembunyikan UI
        if (uiCanvas != null) uiCanvas.SetActive(false);

        // 2. Balik arah badan Sierra
        if (sierraCharacter != null)
        {
            Vector3 scale = sierraCharacter.localScale;
            scale.x = (walkDirection < 0) ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
            sierraCharacter.localScale = scale;

            // 3. Mainkan animasi jalan (Menggunakan Play() biasanya lebih ampuh untuk Aseprite tanpa setup Trigger)
            if (sierraAnimator != null && !string.IsNullOrEmpty(walkAnimationName))
            {
                sierraAnimator.Play(walkAnimationName);
            }
        }

        float elapsedTime = 0f;
        float initialOrthographicSize = mainCamera != null ? mainCamera.orthographicSize : 5f;
        
        // Simpan posisi Z kamera agar tidak maju-mundur secara 3D
        float cameraZ = mainCamera != null ? mainCamera.transform.position.z : -10f;
        Vector3 initialCameraPos = mainCamera != null ? mainCamera.transform.position : Vector3.zero;

        // Loop transisi
        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / transitionDuration; // Nilai dari 0 sampai 1

            // 4. Gerakkan Sierra
            if (sierraCharacter != null)
            {
                sierraCharacter.Translate(Vector3.right * walkDirection * walkSpeed * Time.deltaTime);
            }

            if (mainCamera != null)
            {
                // 5. Zoom Kamera (Orthographic)
                if (mainCamera.orthographic)
                {
                    mainCamera.orthographicSize = Mathf.Lerp(initialOrthographicSize, targetZoomSize, progress);
                }

                // 6. Kamera Mengikuti (Follow) Sierra
                if (sierraCharacter != null)
                {
                    // Target posisi kamera adalah posisi Sierra, tapi Z-nya tetap posisi kamera asli
                    Vector3 targetCameraPos = new Vector3(sierraCharacter.position.x, sierraCharacter.position.y, cameraZ);
                    
                    // Lerp posisi kamera menuju target agar halus
                    mainCamera.transform.position = Vector3.Lerp(initialCameraPos, targetCameraPos, progress);
                }
            }

            yield return null; 
        }

        // 7. Pindah Scene
        SceneManager.LoadScene(playSceneName);
    }

    public void QuitGame()
    {
        if (isTransitioning) return;
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
