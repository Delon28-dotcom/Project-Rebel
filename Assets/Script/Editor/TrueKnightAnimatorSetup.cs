#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class TrueKnightAnimatorSetup : Editor
{
    [MenuItem("Tools/Setup True Knight Animator")]
    public static void Setup()
    {
        string animationsFolder = "Assets/Animations/TrueKnight";
        if (!Directory.Exists(animationsFolder))
        {
            Directory.CreateDirectory(animationsFolder);
            AssetDatabase.ImportAsset(animationsFolder);
        }

        string controllerPath = "Assets/Animations/TrueKnightEnemyController.controller";
        
        // 1. Buat Animator Controller baru (atau timpa jika sudah ada)
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;

        // 2. Petakan PNG sprite sheet ke nama state dan loop setting
        var animMapping = new (string pngPath, string stateName, bool loop)[]
        {
            ("Assets/Sprites/knight-character-sprites-pixel-art/Knight_1/Idle.png", "Idle", true),
            ("Assets/Sprites/knight-character-sprites-pixel-art/Knight_1/Run.png", "Run", true),
            ("Assets/Sprites/knight-character-sprites-pixel-art/Knight_1/Walk.png", "Walk", true),
            ("Assets/Sprites/knight-character-sprites-pixel-art/Knight_1/Attack 1.png", "Attack1", false),
            ("Assets/Sprites/knight-character-sprites-pixel-art/Knight_1/Attack 2.png", "Attack2", false),
            ("Assets/Sprites/knight-character-sprites-pixel-art/Knight_1/Attack 3.png", "Attack3", false),
            ("Assets/Sprites/knight-character-sprites-pixel-art/Knight_1/Defend.png", "Block", false),
            ("Assets/Sprites/knight-character-sprites-pixel-art/Knight_1/Hurt.png", "Take Hit", false),
            ("Assets/Sprites/knight-character-sprites-pixel-art/Knight_1/Dead.png", "Death", false)
        };
        
        int loadedCount = 0;

        foreach (var mapping in animMapping)
        {
            // A. Muat semua sprite dari PNG sheet
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(mapping.pngPath);
            List<Sprite> sprites = new List<Sprite>();
            foreach (var asset in assets)
            {
                if (asset is Sprite sprite)
                {
                    sprites.Add(sprite);
                }
            }

            if (sprites.Count == 0)
            {
                Debug.LogWarning($"[TrueKnightAnimatorSetup] Tidak ada Sprite yang teriris ditemukan di: {mapping.pngPath}. Pastikan sprite sheet sudah di-slice di Sprite Editor.");
                continue;
            }

            // B. Urutkan sprite berdasarkan nama (agar urutan frame-nya berurutan sesuai nomor)
            sprites.Sort((a, b) =>
            {
                int numA = GetTrailingNumber(a.name);
                int numB = GetTrailingNumber(b.name);
                return numA.CompareTo(numB);
            });

            // C. Buat klip animasi baru secara prosedural
            AnimationClip clip = new AnimationClip();
            clip.frameRate = 12f; // 12 Frame Per Detik (cocok untuk pixel art)

            // Set properti loop time
            SerializedObject serializedClip = new SerializedObject(clip);
            SerializedProperty loopTimeProp = serializedClip.FindProperty("m_AnimationClipSettings.m_LoopTime");
            if (loopTimeProp != null)
            {
                loopTimeProp.boolValue = mapping.loop;
                serializedClip.ApplyModifiedProperties();
            }

            // Buat keyframe sprite
            ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[sprites.Count];
            for (int i = 0; i < sprites.Count; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe();
                keyframes[i].time = i / 12f; // Pembagian durasi tiap frame
                keyframes[i].value = sprites[i];
            }

            EditorCurveBinding binding = new EditorCurveBinding();
            binding.type = typeof(SpriteRenderer);
            binding.path = "";
            binding.propertyName = "m_Sprite";

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            // D. Simpan klip animasi (.anim) ke folder
            string clipPath = $"{animationsFolder}/{mapping.stateName}.anim";
            AssetDatabase.CreateAsset(clip, clipPath);
            
            // E. Hubungkan ke State Animator Controller
            AnimatorState state = rootStateMachine.AddState(mapping.stateName);
            state.motion = clip;
            loadedCount++;
        }

        // 3. Cari GameObject True_Knight di scene untuk otomatis dipasangi controller baru ini
        GameObject trueKnightObj = GameObject.Find("True_Knight");
        if (trueKnightObj != null)
        {
            // Hapus komponen-komponen lama yang berkonflik agar tidak mengganggu AI FSM yang baru
            var oldComponents = new string[] { "Enemy", "EnemySenses", "Enemy_Combat", "Enemy_Damage", "EnemyKnightAI", "EnemyWizardAI" };
            foreach (var compName in oldComponents)
            {
                Component comp = trueKnightObj.GetComponent(compName);
                if (comp != null)
                {
                    Undo.DestroyObjectImmediate(comp);
                    Debug.Log($"[TrueKnightAnimatorSetup] Berhasil menghapus komponen lama: {compName}");
                }
            }

            // Pastikan komponen EnemyTrueKnightAI terpasang
            EnemyTrueKnightAI ai = trueKnightObj.GetComponent<EnemyTrueKnightAI>();
            if (ai == null)
            {
                ai = trueKnightObj.AddComponent<EnemyTrueKnightAI>();
                Undo.RegisterCreatedObjectUndo(ai, "Add EnemyTrueKnightAI");
                Debug.Log("[TrueKnightAnimatorSetup] Berhasil menambahkan komponen EnemyTrueKnightAI.");
            }

            Animator animator = trueKnightObj.GetComponentInChildren<Animator>();
            if (animator == null)
            {
                animator = trueKnightObj.GetComponent<Animator>();
            }

            if (animator != null)
            {
                animator.runtimeAnimatorController = controller;
                EditorUtility.SetDirty(animator);
                Debug.Log($"[TrueKnightAnimatorSetup] Berhasil memasang TrueKnightEnemyController ke Animator pada {trueKnightObj.name}");
            }

            // Atur default collider agar pas (True Knight memiliki tinggi visual 2.1 unit, lebar 0.65 unit, pivot di tengah)
            CapsuleCollider2D col = trueKnightObj.GetComponent<CapsuleCollider2D>();
            if (col != null)
            {
                col.offset = new Vector2(0f, 0f); // Offset Y = 0 karena pivot di center
                col.size = new Vector2(0.65f, 2.1f); // Tinggi 2.1 unit menutup dari ujung helm ke boot
                col.direction = CapsuleDirection2D.Vertical;
                EditorUtility.SetDirty(col);
                Debug.Log($"[TrueKnightAnimatorSetup] Berhasil merapikan CapsuleCollider2D pada {trueKnightObj.name}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("True Knight Animator Setup", 
            $"Klip Animasi (.anim) dan Controller berhasil dibuat!\n" +
            $"Sebanyak {loadedCount} animasi disimpan di folder {animationsFolder}.\n" +
            (trueKnightObj != null ? "Berhasil dipasang langsung ke True_Knight di scene." : "Silakan pasang manual ke True_Knight."), 
            "OK");
    }

    private static int GetTrailingNumber(string name)
    {
        string numStr = "";
        for (int i = name.Length - 1; i >= 0; i--)
        {
            if (char.IsDigit(name[i]))
            {
                numStr = name[i] + numStr;
            }
            else
            {
                break;
            }
        }
        int num;
        if (int.TryParse(numStr, out num))
        {
            return num;
        }
        return 0;
    }
}
#endif
