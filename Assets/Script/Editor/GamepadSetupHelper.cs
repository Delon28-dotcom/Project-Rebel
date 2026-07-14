#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public static class GamepadSetupHelper
{
    [MenuItem("Tools/Gamepad Setup Helper")]
    public static void SetupGamepadInActiveScenes()
    {
        int eventSystemCount = 0;
        int modulesUpgraded = 0;

        // 1. Cari semua EventSystem di scene aktif
        EventSystem[] eventSystems = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
        
        foreach (EventSystem es in eventSystems)
        {
            eventSystemCount++;
            
            // Cek apakah menggunakan modul legacy (StandaloneInputModule)
            StandaloneInputModule legacyModule = es.GetComponent<StandaloneInputModule>();
            if (legacyModule != null)
            {
                // Hancurkan modul legacy secara instan
                Object.DestroyImmediate(legacyModule);
                
                // Pasang InputSystemUIInputModule baru (New Input System)
                InputSystemUIInputModule modernModule = es.gameObject.AddComponent<InputSystemUIInputModule>();
                
                // Tandai objek agar tersimpan di scene
                EditorUtility.SetDirty(es.gameObject);
                modulesUpgraded++;
                
                Debug.Log($"[GamepadSetupHelper] Berhasil meningkatkan EventSystem '{es.name}' ke InputSystemUIInputModule.");
            }
            else
            {
                // Pastikan modul modern sudah terpasang
                InputSystemUIInputModule modernModule = es.GetComponent<InputSystemUIInputModule>();
                if (modernModule == null)
                {
                    es.gameObject.AddComponent<InputSystemUIInputModule>();
                    EditorUtility.SetDirty(es.gameObject);
                    modulesUpgraded++;
                    Debug.Log($"[GamepadSetupHelper] Menambahkan InputSystemUIInputModule baru pada '{es.name}'.");
                }
            }
        }

        // Jika EventSystem belum ada sama sekali di scene, buat baru yang kompatibel
        if (eventSystemCount == 0)
        {
            GameObject esObj = new GameObject("EventSystem");
            EventSystem es = esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();
            
            Undo.RegisterCreatedObjectUndo(esObj, "Create EventSystem");
            Debug.Log("[GamepadSetupHelper] Tidak ada EventSystem ditemukan. Membuat EventSystem baru dengan InputSystemUIInputModule.");
            eventSystemCount++;
            modulesUpgraded++;
        }

        // Tampilkan dialog konfirmasi
        EditorUtility.DisplayDialog("Gamepad Setup Helper",
            $"Selesai menyelaraskan input scene!\n\n" +
            $"- Total EventSystem diperiksa: {eventSystemCount}\n" +
            $"- Modul UI ditingkatkan ke Input System modern: {modulesUpgraded}\n\n" +
            $"Sekrung navigasi UI menggunakan Joystick/Analog Gamepad sudah aktif di scene ini!",
            "OK");
    }
}
#endif
