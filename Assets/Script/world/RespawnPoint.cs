using UnityEngine;

public class RespawnPoint : SpawnPoint
{
    [Header("Respawn Point Settings")]
    [Tooltip("Nomor level untuk membedakan respawn point ini (1 = Level 1, 2 = Level 2, 3 = Level 3)")]
    public int levelNumber = 1;

    private void Start()
    {
        // Cari PlayerRespawnManager dan daftarkan diri secara otomatis
        PlayerRespawnManager manager = PlayerRespawnManager.Instance;
        if (manager != null)
        {
            manager.RegisterRespawnPoint(this);
        }
    }
}
