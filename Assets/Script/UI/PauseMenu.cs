using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("GameObject Panel yang berisi seluruh UI Pause Menu")]
    public GameObject pauseMenuUI;

    [Header("Input Settings")]
    [Tooltip("Unity Input Action Reference untuk tombol Pause (opsional)")]
    public InputActionReference pauseAction;
    [Tooltip("Tombol fallback jika tidak memakai Input Action Reference")]
    public KeyCode pauseKey = KeyCode.Escape;

    [Header("Scene Settings")]
    [Tooltip("Nama scene Main Menu untuk tombol Back to Menu")]
    public string mainMenuSceneName = "MainMenu";

    [Header("UI to Hide During Pause")]
    [Tooltip("Masukkan UI lain (seperti HealthHUD atau SpellHotbar) yang ingin dihilangkan saat pause")]
    public GameObject[] uiElementsToHide;

    private bool isPaused = false;

    private void Start()
    {
        // Pastikan menu pause tertutup di awal permainan
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.Enable();
            pauseAction.action.performed += OnPauseActionTriggered;
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.Disable();
            pauseAction.action.performed -= OnPauseActionTriggered;
        }
    }

    private void OnPauseActionTriggered(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    private void Update()
    {
        // Deteksi Gamepad Start Button untuk memicu Pause
        if (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame)
        {
            TogglePause();
            return;
        }

        if (pauseAction == null)
        {
            if (Keyboard.current != null && pauseKey == KeyCode.Escape)
            {
                if (Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    TogglePause();
                }
            }
            else
            {
                try {
                    if (Input.GetKeyDown(pauseKey)) TogglePause();
                } catch { }
            }
        }
    }

    public void TogglePause()
    {
        if (SceneManager.GetActiveScene().name == mainMenuSceneName)
        {
            return;
        }

        if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Resume()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
        
        // Munculkan kembali UI lainnya
        foreach (GameObject ui in uiElementsToHide)
        {
            if (ui != null) ui.SetActive(true);
        }

        Time.timeScale = 1f;
        isPaused = false;
    }

    private void Pause()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(true);

            // Otomatis pilih element UI pertama di Pause Menu agar Gamepad bisa langsung menavigasi menu
            UnityEngine.UI.Selectable firstSelectable = pauseMenuUI.GetComponentInChildren<UnityEngine.UI.Selectable>();
            if (firstSelectable != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(firstSelectable.gameObject);
            }
        }
        
        // Sembunyikan UI lainnya
        foreach (GameObject ui in uiElementsToHide)
        {
            if (ui != null) ui.SetActive(false);
        }

        Time.timeScale = 0f;
        isPaused = true;
    }

    // Fungsi ini bisa dipanggil dari UI Button "Back to Menu"
    public void LoadMainMenu()
    {
        // Pastikan waktu berjalan kembali sebelum pindah scene
        Time.timeScale = 1f;
        isPaused = false;
        
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Fungsi ini bisa dipanggil dari UI Button "Exit"
    public void QuitGame()
    {
        Debug.Log("Keluar dari permainan...");
        Application.Quit();
    }
}
