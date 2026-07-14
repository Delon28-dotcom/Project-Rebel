using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("BGM Clips")]
    public AudioClip mainMenuBGM;
    public AudioClip level1BGM;
    public AudioClip level2BGM; // BGM untuk Level 2
    public AudioClip level3BGM;
    
    [Header("Boss BGM Clips")]
    public AudioClip level1BossBGM; // Bandit Boss
    public AudioClip level2BossBGM; // True Knight Boss
    public AudioClip level3BossBGM; // The King Boss

    [Header("Settings")]
    public float fadeDuration = 1.0f;
    [Range(0f, 1f)] public float bgmVolume = 0.5f;

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;
    private AudioClip currentClip;
    private bool isFading = false;

    private void Awake()
    {
        // Standar Singleton Pattern dengan DontDestroyOnLoad
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        // Mainkan BGM untuk scene aktif saat pertama kali dimuat (berguna saat langsung play dari Level scene di Editor)
        AudioClip targetClip = DetermineBGMForScene(SceneManager.GetActiveScene().name);
        if (targetClip != null)
        {
            PlayClipWithFade(targetClip);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Abaikan jika scene yang dimuat adalah Bootstrap
        if (scene.name == "Bootstrap") return;

        AudioClip targetClip = DetermineBGMForScene(scene.name);
        if (targetClip == null) return; // Abaikan jika scene tidak memiliki BGM khusus
        
        // KUNCI UTAMA: Jika lagu target sama dengan yang sedang berputar, jangan di-restart!
        if (targetClip == currentClip)
        {
            return;
        }

        PlayClipWithFade(targetClip);
    }

    private AudioClip DetermineBGMForScene(string sceneName)
    {
        string lowerName = sceneName.ToLower();

        if (lowerName.Contains("main menu") || lowerName.Contains("menu"))
        {
            return mainMenuBGM;
        }
        // Cek Level 1 (Mendukung level-1, level_1, level1)
        else if (lowerName.Contains("level-1") || lowerName.Contains("level_1") || lowerName.Contains("level1"))
        {
            return level1BGM;
        }
        // Cek Level 2 (Mendukung level-2, level_2, level2)
        else if (lowerName.Contains("level-2") || lowerName.Contains("level_2") || lowerName.Contains("level2"))
        {
            return level2BGM;
        }
        // Cek Level 3 (Mendukung level-3, level_3, level3)
        else if (lowerName.Contains("level-3") || lowerName.Contains("level_3") || lowerName.Contains("level3"))
        {
            return level3BGM;
        }

        return null; // Tidak memutar lagu jika scene tidak dikenali (seperti Bootstrap)
    }

    public void PlayClipWithFade(AudioClip newClip)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(FadeToClip(newClip));
    }

    private IEnumerator FadeToClip(AudioClip newClip)
    {
        isFading = true;
        float startVolume = audioSource.volume;

        // 1. Fade Out BGM lama jika sedang memutar lagu
        if (audioSource.isPlaying && audioSource.clip != null)
        {
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(startVolume, 0f, timer / fadeDuration);
                yield return null;
            }
        }

        audioSource.Stop();
        audioSource.clip = newClip;
        currentClip = newClip;

        // 2. Fade In BGM baru jika ada clip-nya
        if (newClip != null)
        {
            audioSource.Play();
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(0f, bgmVolume, timer / fadeDuration);
                yield return null;
            }
            audioSource.volume = bgmVolume;
        }
        isFading = false;
    }

    private void Update()
    {
        // Sinkronisasi volume secara real-time dari Inspector saat tidak sedang melarut (fading)
        if (!isFading && audioSource != null)
        {
            audioSource.volume = bgmVolume;
        }
    }

    // Fungsi pemanggil BGM Boss khusus saat battle terpicu
    public void PlayBossBGM()
    {
        AudioClip targetBossClip = DetermineBossBGMForScene(SceneManager.GetActiveScene().name);
        if (currentClip != targetBossClip && targetBossClip != null)
        {
            PlayClipWithFade(targetBossClip);
        }
    }

    private AudioClip DetermineBossBGMForScene(string sceneName)
    {
        string lowerName = sceneName.ToLower();

        if (lowerName.Contains("level-1-") || lowerName.Contains("level1") || lowerName.Contains("level 1"))
        {
            return level1BossBGM;
        }
        else if (lowerName.Contains("level-2-") || lowerName.Contains("level2") || lowerName.Contains("level 2"))
        {
            return level2BossBGM;
        }
        else if (lowerName.Contains("level-3-") || lowerName.Contains("level3") || lowerName.Contains("level 3"))
        {
            return level3BossBGM;
        }

        return level3BossBGM; // Fallback default
    }

    // Kembalikan ke BGM level biasa (misal setelah menang atau saat respawn)
    public void RestoreLevelBGM()
    {
        AudioClip levelClip = DetermineBGMForScene(SceneManager.GetActiveScene().name);
        if (currentClip != levelClip)
        {
            PlayClipWithFade(levelClip);
        }
    }
}
