#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class BuildSettingsSetup
{
    [MenuItem("Tools/Sync Scenes to Build Settings")]
    public static void SyncScenes()
    {
        // 1. Temukan semua file scene (.unity) di folder Assets/Scenes
        string[] sceneGUIDs = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" });
        List<string> projectScenePaths = new List<string>();

        foreach (string guid in sceneGUIDs)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.EndsWith(".unity"))
            {
                projectScenePaths.Add(path);
            }
        }

        if (projectScenePaths.Count == 0)
        {
            Debug.LogWarning("[BuildSettingsSetup] Tidak ada file scene yang ditemukan di folder Assets/Scenes!");
            return;
        }

        // 2. Baca konfigurasi Build Settings saat ini
        List<EditorBuildSettingsScene> currentBuildScenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        HashSet<string> currentPaths = new HashSet<string>();
        foreach (var scene in currentBuildScenes)
        {
            currentPaths.Add(scene.path);
        }

        // 3. Urutkan scene secara logis (Bootstrap di index 0, MainMenu di index 1, lalu level-level sisanya)
        List<string> sortedPaths = SortScenes(projectScenePaths);

        List<EditorBuildSettingsScene> newBuildScenes = new List<EditorBuildSettingsScene>();
        bool changed = false;

        foreach (string path in sortedPaths)
        {
            newBuildScenes.Add(new EditorBuildSettingsScene(path, true));
            if (!currentPaths.Contains(path))
            {
                changed = true;
            }
        }

        // Jika ada perbedaan jumlah scene (misal ada scene lama dihapus)
        if (newBuildScenes.Count != currentBuildScenes.Count)
        {
            changed = true;
        }

        // 4. Terapkan perubahan ke Build Settings jika ada perbedaan
        if (changed)
        {
            EditorBuildSettings.scenes = newBuildScenes.ToArray();
            Debug.Log($"[BuildSettingsSetup] Sinkronisasi berhasil! {newBuildScenes.Count} scene telah ditambahkan ke Build Settings.");
            
            // Tampilkan daftar scene yang didaftarkan ke Console untuk verifikasi
            for (int i = 0; i < newBuildScenes.Count; i++)
            {
                Debug.Log($"[{i}] {newBuildScenes[i].path}");
            }
        }
        else
        {
            Debug.Log("[BuildSettingsSetup] Semua scene proyek sudah terdaftar dengan benar di Build Settings.");
        }
    }

    private static List<string> SortScenes(List<string> paths)
    {
        List<string> sorted = new List<string>();
        List<string> tempPaths = new List<string>(paths);

        // Posisikan Bootstrap di urutan pertama (Index 0) - Penting untuk inisialisasi game
        string bootstrap = tempPaths.Find(p => p.ToLower().Contains("bootstrap"));
        if (bootstrap != null)
        {
            sorted.Add(bootstrap);
            tempPaths.Remove(bootstrap);
        }

        // Posisikan MainMenu di urutan kedua (Index 1)
        string mainMenu = tempPaths.Find(p => p.ToLower().Contains("mainmenu") || p.ToLower().Contains("main menu"));
        if (mainMenu != null)
        {
            sorted.Add(mainMenu);
            tempPaths.Remove(mainMenu);
        }

        // Posisikan Gameplay di urutan ketiga (Index 2) jika ada
        string gameplay = tempPaths.Find(p => p.ToLower().Contains("gameplay"));
        if (gameplay != null)
        {
            sorted.Add(gameplay);
            tempPaths.Remove(gameplay);
        }

        // Urutkan level-level sisanya secara alfabetis (level 1, 2, 3...)
        tempPaths.Sort();
        sorted.AddRange(tempPaths);

        return sorted;
    }
}
#endif
