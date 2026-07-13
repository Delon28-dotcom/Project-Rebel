using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerRespawnManager : MonoBehaviour
{
    private static PlayerRespawnManager instance;
    public static PlayerRespawnManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<PlayerRespawnManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("[PlayerRespawnManager]");
                    instance = go.AddComponent<PlayerRespawnManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return instance;
        }
    }

    [Header("Level Default Settings")]
    [Tooltip("Nama scene awal untuk Level 1 jika belum menyentuh checkpoint")]
    public string level1DefaultScene = "level-1-1";
    [Tooltip("Nama scene awal untuk Level 2 jika belum menyentuh checkpoint")]
    public string level2DefaultScene = "Level_2-1"; // Menyesuaikan format kapital dan underscore Level 2
    [Tooltip("Nama scene awal untuk Level 3 jika belum menyentuh checkpoint")]
    public string level3DefaultScene = "level-3-1";

    // Struktur data penyimpan checkpoint agar tidak rusak saat scene ditutup
    private class RespawnPointData
    {
        public string sceneName;
        public string spawnID;
    }

    private Dictionary<int, RespawnPointData> registeredPoints = new Dictionary<int, RespawnPointData>();

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterRespawnPoint(RespawnPoint point)
    {
        if (point == null) return;
        
        RespawnPointData data = new RespawnPointData
        {
            sceneName = point.gameObject.scene.name,
            spawnID = point.spawnID
        };

        if (registeredPoints.ContainsKey(point.levelNumber))
        {
            registeredPoints[point.levelNumber] = data;
        }
        else
        {
            registeredPoints.Add(point.levelNumber, data);
        }
        Debug.Log($"[RespawnManager] Terdaftar Respawn Point untuk Level {point.levelNumber} di scene {data.sceneName} (SpawnID: {data.spawnID})");
    }

    public int DetermineCurrentLevel(string sceneName)
    {
        string lower = sceneName.ToLower();
        
        // Cek Level 1 (Mendukung level-1, level_1, level1)
        if (lower.Contains("level-1") || lower.Contains("level_1") || lower.Contains("level1"))
        {
            return 1;
        }
        // Cek Level 2 (Mendukung level-2, level_2, level2)
        if (lower.Contains("level-2") || lower.Contains("level_2") || lower.Contains("level2"))
        {
            return 2;
        }
        // Cek Level 3 (Mendukung level-3, level_3, level3)
        if (lower.Contains("level-3") || lower.Contains("level_3") || lower.Contains("level3"))
        {
            return 3;
        }
        return 1; // Default fallback
    }

    public void RespawnPlayer(Player player)
    {
        StartCoroutine(RespawnSequence(player));
    }

    private IEnumerator RespawnSequence(Player player)
    {
        if (player == null) yield break;

        // 1. Tentukan level aktif berdasarkan nama scene
        string currentScene = SceneManager.GetActiveScene().name;
        int currentLevel = DetermineCurrentLevel(currentScene);

        // 2. Cari spawn point terdaftar untuk level ini
        string targetScene = "";
        string targetSpawnID = "";

        if (registeredPoints.TryGetValue(currentLevel, out RespawnPointData data))
        {
            targetScene = data.sceneName;
            targetSpawnID = data.spawnID;
        }
        else
        {
            // Fallback jika belum menyentuh checkpoint/respawn point di level tersebut
            targetSpawnID = "RESPAWN";
            if (currentLevel == 1) targetScene = level1DefaultScene;
            else if (currentLevel == 2) targetScene = level2DefaultScene;
            else if (currentLevel == 3) targetScene = level3DefaultScene;
        }

        Debug.Log($"[RespawnManager] Memulai respawn ke Level {currentLevel} (Scene: {targetScene}, SpawnID: {targetSpawnID})");

        // 3. Muat ulang scene via RoomTransitionManager terlebih dahulu (sementara player tetap mati di fade-out)
        RoomTransitionManager transitionManager = ServiceLocator.Get<RoomTransitionManager>(false);
        if (transitionManager != null)
        {
            transitionManager.EnterRoom(targetScene, targetSpawnID);
            
            // Tunggu hingga transisi fade-out dan pemindahan posisi selesai (sekitar 0.7 detik)
            yield return new WaitForSeconds(0.7f);

            // Tutup overlay layar GameOver merah
            if (GameOverManager.Instance != null)
            {
                GameOverManager.Instance.redScreenOverlay.gameObject.SetActive(false);
                GameOverManager.Instance.gameOverText.SetActive(false);
                GameOverManager.Instance.gameOverButtons.SetActive(false);
                GameOverManager.Instance.ResetCameraZoom(); // Pastikan zoom kamera kembali normal
                
                // Nyalakan kembali elemen HUD game biasa
                foreach (GameObject ui in GameOverManager.Instance.uiElementsToHide)
                {
                    if (ui != null) ui.SetActive(true);
                }
            }
        }
        else
        {
            // Fallback load biasa jika di-run tanpa Bootstrap scene
            SceneManager.LoadScene(targetScene);
            yield return new WaitForSeconds(0.1f);
        }

        // 4. Pulihkan kesehatan player sepenuhnya SETELAH berhasil teleport
        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth == null) playerHealth = player.GetComponentInChildren<Health>();
        
        if (playerHealth != null)
        {
            playerHealth.health = playerHealth.maxHealth;
            playerHealth.OnHealthChanged?.Invoke();
        }

        // 5. Ubah warna visual sprite kembali normal (tidak hitam/mati)
        SpriteRenderer[] renderers = player.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in renderers)
        {
            sr.color = Color.white; 
        }

        // 6. Ubah state player kembali ke Idle
        player.ChangeState(player.IdleState);
    }
}
