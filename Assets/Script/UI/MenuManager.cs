using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    [Tooltip("Daftar seluruh menu panel yang dikontrol oleh pengelola ini")]
    [SerializeField] private List<MenuPanel> menuPanels = new List<MenuPanel>();
    
    [Header("Shortcut Input Settings")]
    [Tooltip("Tombol keyboard untuk membuka/menutup menu Progression utama")]
    [SerializeField] private KeyCode toggleKey = KeyCode.C;
    
    [Tooltip("Tombol keyboard untuk menutup menu yang aktif paling atas")]
    [SerializeField] private KeyCode closeAllKey = KeyCode.Escape;

    private Stack<MenuPanel> openMenuStack = new Stack<MenuPanel>();
    private MenuPanel lastActiveMenu;

    private void Start()
    {
        // Daftarkan dirinya ke ServiceLocator agar bisa diakses secara global jika dibutuhkan
        ServiceLocator.Register(this);

        // Tutup semua panel secara instan saat game dimulai agar rapi
        foreach (MenuPanel panel in menuPanels)
        {
            if (panel != null)
            {
                panel.gameObject.SetActive(false);
                CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 0f;
                }
            }
        }
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<MenuManager>();
    }

    private void Update()
    {
        // 1. Deteksi input tombol C untuk Toggle Menu Progression
        if (Input.GetKeyDown(toggleKey))
        {
            Debug.Log($"[MenuManager] Toggle key '{toggleKey}' pressed!");
            ToggleMainMenu();
        }

        // 2. Deteksi input Escape untuk menutup menu aktif teratas
        if (Input.GetKeyDown(closeAllKey) && openMenuStack.Count > 0)
        {
            Debug.Log($"[MenuManager] Close key '{closeAllKey}' pressed!");
            CloseTopMenu();
        }
    }

    public void ToggleMainMenu()
    {
        if (menuPanels.Count == 0) return;

        if (openMenuStack.Count == 0)
        {
            // Buka menu terakhir yang sempat diakses pemain, atau menu pertama jika belum pernah membuka
            MenuPanel targetMenu = lastActiveMenu != null ? lastActiveMenu : menuPanels[0];
            OpenMenu(targetMenu);
        }
        else
        {
            // Jika ada menu terbuka, tutup semua menu secara langsung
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

        // Buka menu baru
        menu.Open();
        openMenuStack.Push(menu);
        lastActiveMenu = menu;

        UpdateGamePauseState();
    }

    public void CloseTopMenu()
    {
        if (openMenuStack.Count == 0) return;

        MenuPanel topMenu = openMenuStack.Pop();
        topMenu.Close();

        UpdateGamePauseState();
    }

    public void CloseAllMenus()
    {
        while (openMenuStack.Count > 0)
        {
            MenuPanel menu = openMenuStack.Pop();
            if (menu != null)
            {
                menu.Close();
            }
        }

        UpdateGamePauseState();
    }

    private void UpdateGamePauseState()
    {
        bool shouldPause = false;
        
        // Periksa apakah ada menu terbuka yang mewajibkan pause permainan
        foreach (MenuPanel menu in openMenuStack)
        {
            if (menu != null && menu.pauseGameWhenOpen)
            {
                shouldPause = true;
                break;
            }
        }

        // Jeda waktu jalannya game (Time.timeScale = 0f) agar pergerakan & physics berhenti sementara
        Time.timeScale = shouldPause ? 0f : 1f;
    }
}
