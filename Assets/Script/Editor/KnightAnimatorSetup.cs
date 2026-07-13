#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class KnightAnimatorSetup : Editor
{
    [MenuItem("Tools/Setup Knight Animator")]
    public static void Setup()
    {
        string path = "Assets/Animations/HeroKnightEnemyController.controller";
        
        // 1. Buat Animator Controller baru (atau timpa jika sudah ada)
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        
        // 2. Dapatkan state machine dari base layer pertama (index 0)
        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;

        // 3. Nama klip animasi asli (.anim) yang ada di folder
        // Kita petakan ke nama state FSM yang ringkas
        var animMapping = new (string clipName, string stateName)[]
        {
            ("HeroKnight_Idle", "Idle"),
            ("HeroKnight_Run", "Run"),
            ("HeroKnight_Attack1", "Attack1"),
            ("HeroKnight_Attack2", "Attack2"),
            ("HeroKnight_Attack3", "Attack3"),
            ("HeroKnight_Block", "Block"),
            ("HeroKnight_Hurt", "Take Hit"),
            ("HeroKnight_Death", "Death")
        };
        
        int loadedCount = 0;

        foreach (var mapping in animMapping)
        {
            string clipPath = $"Assets/Animations/{mapping.clipName}.anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);

            if (clip != null)
            {
                // Nonaktifkan Loop Time untuk Attack, Block, Take Hit, dan Death 
                // agar animasinya tidak berulang terus-menerus (looping)
                if (mapping.stateName.StartsWith("Attack") || mapping.stateName == "Death" || mapping.stateName == "Take Hit" || mapping.stateName == "Block")
                {
                    SerializedObject serializedClip = new SerializedObject(clip);
                    SerializedProperty loopTimeProp = serializedClip.FindProperty("m_AnimationClipSettings.m_LoopTime");
                    if (loopTimeProp != null)
                    {
                        loopTimeProp.boolValue = false;
                        serializedClip.ApplyModifiedProperties();
                        EditorUtility.SetDirty(clip);
                    }
                }

                // Tambahkan state ke Animator Controller
                AnimatorState state = rootStateMachine.AddState(mapping.stateName);
                state.motion = clip;
                loadedCount++;
            }
            else
            {
                Debug.LogWarning($"[KnightAnimatorSetup] File animasi tidak ditemukan di path: {clipPath}");
            }
        }

        // 4. Cari GameObject knight di scene untuk otomatis dipasangi controller baru ini
        GameObject knightObj = GameObject.Find("knight");
        if (knightObj != null)
        {
            Animator animator = knightObj.GetComponentInChildren<Animator>();
            if (animator == null)
            {
                animator = knightObj.GetComponent<Animator>();
            }

            if (animator != null)
            {
                animator.runtimeAnimatorController = controller;
                EditorUtility.SetDirty(animator);
                Debug.Log($"[KnightAnimatorSetup] Berhasil memasang HeroKnightEnemyController ke Animator pada {knightObj.name}");
            }
            else
            {
                Debug.LogWarning("[KnightAnimatorSetup] GameObject knight ditemukan, tetapi tidak memiliki komponen Animator!");
            }
        }
        else
        {
            Debug.Log("[KnightAnimatorSetup] GameObject 'knight' tidak aktif atau tidak ditemukan di scene saat ini.");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Knight Animator Setup", 
            $"Animator Controller berhasil dibuat dengan {loadedCount} clip animasi!\n" +
            (knightObj != null ? "Berhasil dipasang langsung ke Animator knight di Scene." : "Harap pasang secara manual ke Animator knight karena objek tidak aktif/ditemukan di scene saat ini."), 
            "OK");
    }
}
#endif
