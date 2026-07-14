using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class NPCInteractable : MonoBehaviour
{
    [Header("UI & Dialog")]
    [Tooltip("Objek visual yang menampilkan teks 'Tekan E untuk Berbicara' (bisa berupa GameObject teks atau ikon)")]
    public GameObject promptUI;

    [Tooltip("Script CutsceneManager yang menyimpan data dialog NPC ini")]
    public CutsceneManager dialogueData;

    private PlayerInput playerInput;
    private bool isPlayerInRange = false;
    
    private TMPro.TextMeshPro promptTextComponent;
    private string originalPromptText = "";

    private void Start()
    {
        if (promptUI != null)
        {
            // Coba ambil komponen text jika user memakai objek yang sama untuk Prompt & Dialog
            promptTextComponent = promptUI.GetComponent<TMPro.TextMeshPro>();
            if (promptTextComponent != null)
            {
                originalPromptText = promptTextComponent.text;
                // Jika teks terlanjur dihapus oleh CutsceneManager, kita paksa tulis defaultnya
                if (string.IsNullOrEmpty(originalPromptText)) 
                {
                    originalPromptText = "Tekan E";
                }
            }

            promptUI.SetActive(false); // Sembunyikan prompt di awal
        }

        // Jika tidak diset secara manual, coba cari di komponen GameObject ini sendiri
        if (dialogueData == null)
        {
            dialogueData = GetComponent<CutsceneManager>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Mengecek apakah yang masuk adalah player
        PlayerInput input = collision.GetComponentInParent<PlayerInput>();
        if (input != null)
        {
            playerInput = input;
            isPlayerInRange = true;
            
            if (promptUI != null)
            {
                if (promptTextComponent != null)
                {
                    promptTextComponent.text = originalPromptText; // Kembalikan teks "Tekan E"
                }
                promptUI.SetActive(true); // Munculkan tulisan
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerInput input = collision.GetComponentInParent<PlayerInput>();
        if (input != null && input == playerInput)
        {
            isPlayerInRange = false;
            playerInput = null;

            if (promptUI != null)
            {
                promptUI.SetActive(false); // Sembunyikan tulisan "Tekan E"
            }
        }
    }

    private bool wasCutsceneActive = false;

    private void Update()
    {
        if (!isPlayerInRange || playerInput == null || dialogueData == null) return;

        // Mendeteksi jika dialog baru saja selesai (berubah dari aktif menjadi tidak aktif)
        if (wasCutsceneActive && !dialogueData.IsCutsceneActive)
        {
            // Munculkan kembali tulisan "Tekan E" jika pemain masih di dekat NPC
            if (promptUI != null)
            {
                if (promptTextComponent != null) promptTextComponent.text = originalPromptText;
                promptUI.SetActive(true);
            }
        }
        wasCutsceneActive = dialogueData.IsCutsceneActive;

        // Mendeteksi tombol Interact (biasanya diset ke tombol E di Input System)
        bool pressInteract = false;
        if (playerInput.actions != null && playerInput.actions.FindAction("Interact") != null)
        {
            pressInteract = playerInput.actions["Interact"].WasPressedThisFrame();
        }

        // Atau menggunakan deteksi tombol standar Input System (sebagai alternatif jika Interact error)
        bool backupInteract = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame;

        // Fallback Gamepad: Tombol A/Cross (buttonSouth) atau X/Square (buttonWest)
        bool gamepadInteract = UnityEngine.InputSystem.Gamepad.current != null && 
            (UnityEngine.InputSystem.Gamepad.current.buttonSouth.wasPressedThisFrame || 
             UnityEngine.InputSystem.Gamepad.current.buttonWest.wasPressedThisFrame);

        if (pressInteract || backupInteract || gamepadInteract)
        {
            // Jika dialog sedang berjalan, biarkan CutsceneManager yang menangani pencetan tombol E (untuk skip)
            // Jangan mulai ulang (StartCutscene) dari awal!
            if (dialogueData.IsCutsceneActive) return;

            // Sembunyikan prompt ketika mulai bicara, KECUALI jika promptUI dan floatingText menggunakan objek yang sama!
            if (promptUI != null)
            {
                if (dialogueData.floatingText != null && promptUI == dialogueData.floatingText.gameObject)
                {
                    // Jangan di-disable, karena objek ini akan dipakai untuk ngetik teks dialog
                    // Cukup kosongkan saja teksnya
                    if (promptTextComponent != null) promptTextComponent.text = "";
                }
                else
                {
                    promptUI.SetActive(false); // Aman untuk di-disable jika objeknya beda
                }
            }

            // Mulai dialog
            dialogueData.StartCutscene();
        }
    }
}
