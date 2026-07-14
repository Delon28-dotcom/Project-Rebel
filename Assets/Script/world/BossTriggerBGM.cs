using UnityEngine;

public class BossTriggerBGM : MonoBehaviour
{
    [Header("Detection Settings")]
    [Tooltip("Jika diaktifkan, BGM Boss terpicu saat Player masuk ke Trigger Collider 2D objek ini (berguna jika ditaruh di pintu masuk arena).")]
    public bool useTriggerCollider = true;

    [Tooltip("Jika lebih besar dari 0, BGM Boss terpicu saat jarak Player ke objek ini kurang dari nilai ini (berguna jika ditaruh langsung pada boss).")]
    public float triggerDistance = 8f;

    [Header("Components")]
    [Tooltip("Komponen Health milik boss. Jika diisi, BGM akan otomatis kembali ke BGM level biasa saat boss mati.")]
    public Health bossHealth;

    private Transform playerTransform;
    private bool bgmTriggered = false;

    /// <summary>
    /// Set ini ke TRUE sebelum boss mati karena transformasi (bukan mati sesungguhnya),
    /// agar BGM boss tidak dihentikan di tengah fase pertarungan.
    /// </summary>
    [HideInInspector] public bool suppressNextDeathRestore = false;

    private void Awake()
    {
        // Cari komponen Health di objek ini jika belum diisi secara manual di Inspector
        if (bossHealth == null)
        {
            bossHealth = GetComponent<Health>();
        }
        if (bossHealth == null)
        {
            bossHealth = GetComponentInChildren<Health>();
        }
    }

    private void OnEnable()
    {
        if (bossHealth != null)
        {
            bossHealth.OnDeath += HandleBossDeath;
        }
    }

    private void OnDisable()
    {
        if (bossHealth != null)
        {
            bossHealth.OnDeath -= HandleBossDeath;
        }
    }

    private void Start()
    {
        // Temukan Player di scene secara otomatis
        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void Update()
    {
        if (bgmTriggered || useTriggerCollider || playerTransform == null) return;

        // Cek deteksi berbasis jarak ke player
        if (triggerDistance > 0f)
        {
            float dist = Vector2.Distance(transform.position, playerTransform.position);
            if (dist <= triggerDistance)
            {
                TriggerBossMusic();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!useTriggerCollider || bgmTriggered) return;

        // Deteksi jika yang menabrak trigger adalah Player
        if (collision.CompareTag("Player") || collision.GetComponent<Player>() != null)
        {
            TriggerBossMusic();
        }
    }

    private void TriggerBossMusic()
    {
        if (bgmTriggered) return;
        bgmTriggered = true;

        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.PlayBossBGM();
            Debug.Log($"[BossTriggerBGM] Player mendekati/melawan boss {gameObject.name}. Memutar BGM Boss!");
        }
    }

    private void HandleBossDeath(Vector2 deathSource)
    {
        // Jika flag ini aktif, berarti kematian ini adalah TRANSFORMASI (bukan mati sesungguhnya).
        // Tahan BGM boss agar tetap berbunyi, dan reset flag untuk kematian berikutnya.
        if (suppressNextDeathRestore)
        {
            suppressNextDeathRestore = false;
            Debug.Log($"[BossTriggerBGM] Boss {gameObject.name} bertransformasi. BGM Boss tetap dipertahankan.");
            return;
        }

        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.RestoreLevelBGM();
            Debug.Log($"[BossTriggerBGM] Boss {gameObject.name} kalah permanen! Mengembalikan BGM Level biasa.");
        }

        // Picu layar Boss Defeated secara otomatis jika UI aktif di scene
        if (BossDefeatedUI.Instance != null)
        {
            BossDefeatedUI.Instance.ShowBossDefeatedScreen();
        }
    }
}
