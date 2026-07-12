#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class DamagePopupSetup : Editor
{
    [MenuItem("Tools/Setup Damage Popups")]
    public static void Setup()
    {
        // 1. Buat folder Prefabs jika belum ada
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        string prefabPath = "Assets/Prefabs/DamagePopup.prefab";

        // 2. Buat GameObject Canvas
        GameObject canvasObj = new GameObject("DamagePopup");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Set ukuran canvas agar pas
        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(100f, 50f);
        canvasObj.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);

        // 3. Buat UI Text Anak
        GameObject textObj = new GameObject("TextElement");
        textObj.transform.SetParent(canvasObj.transform, false);
        Text textComponent = textObj.AddComponent<Text>();
        textComponent.alignment = TextAnchor.MiddleCenter;
        textComponent.fontSize = 24;
        
        // Cari font Arial atau default
        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (defaultFont == null)
        {
            defaultFont = AssetDatabase.GetBuiltinExtraResource<Font>("Arial.ttf");
        }
        textComponent.font = defaultFont;
        textComponent.text = "0";
        textComponent.color = Color.white;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        // 4. Pasang komponen DamagePopup
        DamagePopup popupScript = canvasObj.AddComponent<DamagePopup>();
        
        // Gunakan SerializedObject untuk assign field [SerializeField] private Text textElement
        SerializedObject serializedPopup = new SerializedObject(popupScript);
        SerializedProperty textProperty = serializedPopup.FindProperty("textElement");
        if (textProperty != null)
        {
            textProperty.objectReferenceValue = textComponent;
        }
        serializedPopup.ApplyModifiedProperties();

        // 5. Simpan sebagai Prefab
        GameObject prefabAsset = PrefabUtility.SaveAsPrefabAsset(canvasObj, prefabPath);
        DestroyImmediate(canvasObj);

        Debug.Log("Success: Prefab DamagePopup berhasil dibuat di: " + prefabPath);

        // 6. Cari prefab Player dan Enemy untuk dipasangi referensi ini
        string[] playerGuids = AssetDatabase.FindAssets("Player t:prefab");
        string[] enemyGuids = AssetDatabase.FindAssets("Enemy t:prefab");

        int assignedCount = 0;

        foreach (string guid in playerGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (playerPrefab != null)
            {
                Health health = playerPrefab.GetComponentInChildren<Health>();
                if (health != null)
                {
                    health.damagePopupPrefab = prefabAsset;
                    EditorUtility.SetDirty(playerPrefab);
                    assignedCount++;
                    Debug.Log("Success: Menghubungkan DamagePopup ke Health Player di: " + path);
                }
            }
        }

        foreach (string guid in enemyGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (enemyPrefab != null)
            {
                Health health = enemyPrefab.GetComponentInChildren<Health>();
                if (health != null)
                {
                    health.damagePopupPrefab = prefabAsset;
                    EditorUtility.SetDirty(enemyPrefab);
                    assignedCount++;
                    Debug.Log("Success: Menghubungkan DamagePopup ke Health Enemy di: " + path);
                }
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Damage Popup Setup", 
            $"Prefab berhasil dibuat!\nBerhasil menghubungkan ke {assignedCount} komponen Health di prefabs.", "OK");
    }
}
#endif
