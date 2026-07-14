using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // Diperlukan untuk mendukung InputActionReference (Unity New Input System)
using UnityEngine.EventSystems; // Untuk navigasi UI via Gamepad

public class MenuManager : MonoBehaviour
{
    [Header("Menu Action Settings")]
    [Tooltip("Unity Input Action Reference untuk membuka/menutup menu (New Input System)")]
    public InputActionReference menuToggleAction;

    [Tooltip("Panel menu default yang akan dibuka pertama kali (contoh: PlayerProgression)")]
    public MenuPanel defaultPanel;

    [Tooltip("Durasi transisi memudar (fade) menu")]
    public float fadeDuration = 0.25f;

    [Header("Fallback Key Settings")]
    [Tooltip("Tombol keyboard fallback jika Input Action tidak dipasang")]
    [SerializeField] private KeyCode toggleKey = KeyCode.C;
    
    [Tooltip("Tombol keyboard untuk menutup menu yang sedang aktif")]
    [SerializeField] private KeyCode closeAllKey = KeyCode.Escape;

    private Stack<MenuPanel> openMenuStack = new Stack<MenuPanel>();
    private MenuPanel lastActiveMenu;

    private void Start()
    {
        // Daftarkan ke ServiceLocator
        ServiceLocator.Register(this);

        // Pastikan defaultPanel tersembunyi secara instan saat game baru dimulai
        if (defaultPanel != null)
        {
            defaultPanel.gameObject.SetActive(false);
            CanvasGroup canvasGroup = defaultPanel.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
            }
        }
    }

    private void OnEnable()
    {
        // Jika Input Action dipasang, lakukan pendaftaran listener event
        if (menuToggleAction != null)
        {
            menuToggleAction.action.Enable();
            menuToggleAction.action.performed += OnToggleMenuAction;
        }
    }

    private void OnDisable()
    {
        if (menuToggleAction != null)
        {
            menuToggleAction.action.Disable();
            menuToggleAction.action.performed -= OnToggleMenuAction;
        }
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<MenuManager>();
    }

    // Dipanggil saat tombol input action (New Input System) ditekan
    private void OnToggleMenuAction(InputAction.CallbackContext context)
    {
        Debug.Log("[MenuManager] New Input System: Menu Toggle Action triggered!");
        ToggleMainMenu();
    }

    private void Update()
    {
        // Deteksi Gamepad Input untuk navigasi menu
        if (Gamepad.current != null)
        {
            // Gamepad Select/Back/View button untuk membuka status menu (TAB/C)
            if (Gamepad.current.selectButton.wasPressedThisFrame)
            {
                Debug.Log("[MenuManager] Gamepad Select button detected!");
                ToggleMainMenu();
            }

            // Gamepad B Button (buttonEast) untuk menutup menu teratas
            if (Gamepad.current.buttonEast.wasPressedThisFrame && openMenuStack.Count > 0)
            {
                Debug.Log("[MenuManager] Gamepad B button detected!");
                CloseTopMenu();
            }
        }

        // Jika Input Action (New Input System) tidak dipasang, gunakan fallback keyboard (mendukung C maupun TAB)
        if (menuToggleAction == null && (IsKeyPressed(toggleKey) || IsKeyPressed(KeyCode.Tab)))
        {
            Debug.Log($"[MenuManager] Toggle key or Tab detected!");
            ToggleMainMenu();
        }

        // Deteksi input Escape untuk menutup menu aktif teratas
        if (IsKeyPressed(closeAllKey) && openMenuStack.Count > 0)
        {
            Debug.Log($"[MenuManager] Close key '{closeAllKey}' detected!");
            CloseTopMenu();
        }
    }

    // Helper untuk mengecek penekanan tombol secara aman baik pada New Input System maupun Legacy Input
    private bool IsKeyPressed(KeyCode key)
    {
        if (Keyboard.current != null)
        {
            switch (key)
            {
                case KeyCode.C: return Keyboard.current.cKey.wasPressedThisFrame;
                case KeyCode.Escape: return Keyboard.current.escapeKey.wasPressedThisFrame;
                case KeyCode.Tab: return Keyboard.current.tabKey.wasPressedThisFrame;
                case KeyCode.I: return Keyboard.current.iKey.wasPressedThisFrame;
                case KeyCode.P: return Keyboard.current.pKey.wasPressedThisFrame;
            }
        }
        
        // Fallback ke legacy input manager jika New Input System tidak terdeteksi
        return Input.GetKeyDown(key);
    }

    public void ToggleMainMenu()
    {
        // Gunakan defaultPanel sebagai sasaran utama toggle (seperti di video)
        if (defaultPanel == null)
        {
            Debug.LogWarning("[MenuManager] Default Panel belum dipasang di Inspector!");
            return;
        }

        if (openMenuStack.Count == 0)
        {
            OpenMenu(defaultPanel);
        }
        else
        {
            CloseAllMenus();
        }
    }

    public void OpenMenu(MenuPanel menu)
    {
        if (menu == null) return;

        Debug.Log($"[MenuManager] Opening menu panel: {menu.name}");

        // JAMINAN MUTLAK: Jika parent dari sub-menu ini dinonaktifkan (grayed-out di Editor),
        // aktifkan parent-nya secara otomatis agar visual menu bisa muncul di layar.
        if (menu.transform.parent != null && !menu.transform.parent.gameObject.activeSelf)
        {
            menu.transform.parent.gameObject.SetActive(true);
        }

        // Cegah pembukaan ganda pada menu yang sama
        if (openMenuStack.Contains(menu)) return;

        // Buka menu baru dengan durasi fade terpusat
        menu.Open(fadeDuration);
        openMenuStack.Push(menu);
        lastActiveMenu = menu;

        // Otomatis fokus/pilih elemen UI pertama yang bisa dinavigasi agar Gamepad bisa langsung mengontrol
        UnityEngine.UI.Selectable firstSelectable = menu.GetComponentInChildren<UnityEngine.UI.Selectable>();
        if (firstSelectable != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectable.gameObject);
        }

        UpdateGamePauseState();
    }

    public void CloseTopMenu()
    {
        if (openMenuStack.Count == 0) return;

        MenuPanel topMenu = openMenuStack.Pop();
        if (topMenu != null)
        {
            topMenu.Close(fadeDuration);
        }

        UpdateGamePauseState();
    }

    public void CloseAllMenus()
    {
        while (openMenuStack.Count > 0)
        {
            MenuPanel menu = openMenuStack.Pop();
            if (menu != null)
            {
                menu.Close(fadeDuration);
            }
        }

        UpdateGamePauseState();
    }

    private void UpdateGamePauseState()
    {
        // Jeda waktu jalannya game (Time.timeScale = 0f) jika ada menu yang terbuka
        bool shouldPause = openMenuStack.Count > 0;
        Time.timeScale = shouldPause ? 0f : 1f;
    }
}
