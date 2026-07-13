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
    [Tooltip("Kecepatan munculnya huruf")]
    public float typeSpeed = 0.05f;
    [Tooltip("Seberapa tinggi teks melayang di atas karakter")]
    public float yOffset = 2.5f; 

    [Header("Dialogue Sequence")]
    public List<DialogueLine> dialogues;

    [Header("Scene Transition")]
    [Tooltip("Nama scene yang akan dituju setelah dialog selesai")]
    public string nextSceneName = "level-1-1";

    private int currentLineIndex = 0;
    private bool isTyping = false;
    private bool isCutsceneActive = false;
    private Coroutine typingCoroutine;

    private void Start()
    {
        if (floatingText != null)
        {
            floatingText.text = "";
        }
        
        // Memulai cutscene secara otomatis saat scene terbuka
        StartCutscene();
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

        // Mendeteksi tombol Spasi menggunakan sistem Input baru
        if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (isTyping)
            {
                // Jika sedang proses ngetik dan pemain pencet Spasi -> langsung tampilkan semua teksnya
                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                floatingText.text = dialogues[currentLineIndex].text;
                isTyping = false;
            }
            else
            {
                // Jika teks sudah tampil semua dan pemain pencet Spasi -> lanjut ke kalimat berikutnya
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
