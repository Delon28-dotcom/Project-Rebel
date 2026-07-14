using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class DialogueLine
{
    [Tooltip("Karakter yang sedang berbicara")]
    public Transform speaker;
    
    [Tooltip("Teks yang diucapkan")]
    [TextArea(2, 4)]
    public string text;
}

public class CutsceneManager : MonoBehaviour
{
    [Header("UI Reference")]
    [Tooltip("Objek TextMeshPro (bukan UGUI) yang melayang di udara")]
    public TextMeshPro floatingText; 

    [Header("Settings")]
    [Tooltip("Apakah dialog akan langsung berjalan saat scene dimulai?")]
    public bool playOnStart = true;
    [Tooltip("Apakah dialog berlanjut otomatis tanpa perlu ditekan Spasi/E?")]
    public bool autoProceed = false;
    [Tooltip("Lama waktu jeda sebelum pindah kalimat (jika Auto Proceed aktif)")]
    public float autoProceedDelay = 2.0f;
    [Tooltip("Kecepatan munculnya huruf")]
    public float typeSpeed = 0.05f;
    [Tooltip("Seberapa tinggi teks melayang di atas karakter")]
    public float yOffset = 2.5f; 

    [Header("Dialogue Sequence")]
    public List<DialogueLine> dialogues;

    [Header("Scene Transition")]
    [Tooltip("Nama scene yang akan dituju setelah dialog selesai. (Kosongkan jika tidak ingin pindah scene)")]
    public string nextSceneName = "level-1-1";

    private int currentLineIndex = 0;
    private bool isTyping = false;
    private bool isCutsceneActive = false;
    private Coroutine typingCoroutine;
    
    // Properti publik agar script lain bisa mengecek status cutscene
    public bool IsCutsceneActive { get { return isCutsceneActive; } }

    private void Start()
    {
        if (floatingText != null)
        {
            floatingText.text = "";
        }
        
        // Memulai cutscene secara otomatis jika playOnStart dicentang
        if (playOnStart)
        {
            StartCutscene();
        }
    }

    public void StartCutscene()
    {
        if (dialogues == null || dialogues.Count == 0 || floatingText == null) return;
        
        isCutsceneActive = true;
        currentLineIndex = 0;
        PlayNextLine();
    }

    private void Update()
    {
        if (!isCutsceneActive) return;

        // Cek tombol Spasi
        bool pressSpace = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame;
        // Cek tombol E (sebagai opsi tambahan agar seragam dengan tombol interact NPC)
        bool pressE = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame;

        // Fallback Gamepad: Tombol A/Cross (buttonSouth) atau X/Square (buttonWest)
        bool gamepadPress = UnityEngine.InputSystem.Gamepad.current != null && 
            (UnityEngine.InputSystem.Gamepad.current.buttonSouth.wasPressedThisFrame || 
             UnityEngine.InputSystem.Gamepad.current.buttonWest.wasPressedThisFrame);

        if (pressSpace || pressE || gamepadPress)
        {
            if (isTyping)
            {
                // Jika sedang proses ngetik -> langsung tampilkan semua teksnya
                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                floatingText.text = dialogues[currentLineIndex].text;
                isTyping = false;
                
                // Jika auto-proceed aktif, langsung mulai hitung mundur
                if (autoProceed)
                {
                    typingCoroutine = StartCoroutine(AutoProceedWait());
                }
            }
            else
            {
                // Jika teks sudah tampil semua dan pemain pencet Spasi -> langsung lanjut ke kalimat berikutnya
                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                AdvanceLine();
            }
        }

        // Terus update posisi teks agar mengikuti kepala karakter jika karakternya kebetulan sedang jalan
        if (currentLineIndex < dialogues.Count)
        {
            Transform currentSpeaker = dialogues[currentLineIndex].speaker;
            if (currentSpeaker != null && floatingText != null)
            {
                floatingText.transform.position = currentSpeaker.position + Vector3.up * yOffset;
            }
        }
    }

    private void AdvanceLine()
    {
        currentLineIndex++;
        if (currentLineIndex < dialogues.Count)
        {
            PlayNextLine();
        }
        else
        {
            EndCutscene();
        }
    }

    private void PlayNextLine()
    {
        DialogueLine line = dialogues[currentLineIndex];
        
        if (line.speaker != null && floatingText != null)
        {
            floatingText.transform.position = line.speaker.position + Vector3.up * yOffset;
        }

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeText(line.text));
    }

    private IEnumerator AutoProceedWait()
    {
        yield return new WaitForSeconds(autoProceedDelay);
        if (isCutsceneActive)
        {
            AdvanceLine();
        }
    }

    private IEnumerator TypeText(string textToType)
    {
        isTyping = true;
        floatingText.text = "";

        // Efek mesin ketik: memunculkan huruf satu per satu
        foreach (char c in textToType.ToCharArray())
        {
            floatingText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        isTyping = false;

        if (autoProceed)
        {
            typingCoroutine = StartCoroutine(AutoProceedWait());
        }
    }

    private void EndCutscene()
    {
        isCutsceneActive = false;
        
        if (floatingText != null)
        {
            floatingText.text = ""; // Bersihkan teks saat cerita selesai
        }
        
        Debug.Log("Cerita Selesai! Berpindah ke: " + nextSceneName);
        
        // Pindah ke scene berikutnya secara otomatis
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        }
    }
}
