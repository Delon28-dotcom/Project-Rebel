#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class KingAnimatorSetup : Editor
{
    [MenuItem("Tools/Setup King Animator")]
    public static void Setup()
    {
        string path = "Assets/Sprites/Medieval King Pack 2/Animations/TheKingController.controller";
        
        // 1. Buat Animator Controller baru (atau timpa jika sudah ada)
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        
        // 2. Dapatkan state machine dari base layer pertama (index 0)
        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;

        // 3. Nama file animasi asli (.anim) yang ada di folder
        string[] animNames = { "Idle", "Run", "Jump", "Fall", "Attack1", "Attack2", "Attack3anim", "Take Hit", "Death" };
        
        int loadedCount = 0;

        foreach (string name in animNames)
        {
            string clipPath = $"Assets/Sprites/Medieval King Pack 2/Animations/{name}.anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);

            if (clip != null)
            {
                // PENGAMAN MUTLAK: Nonaktifkan Loop Time untuk Attack, Take Hit, dan Death 
                // agar animasinya tidak berulang terus-menerus (looping).
                if (name.StartsWith("Attack") || name == "Death" || name == "Take Hit")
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

                // Bersihkan nama state agar cocok dengan anim.Play() di kode:
                // "Attack3anim" menjadi "Attack3", lainnya tetap sama
                string stateName = name;
                if (name == "Attack3anim")
                {
                    stateName = "Attack3";
                }

                // Tambahkan state ke Animator Controller
                AnimatorState state = rootStateMachine.AddState(stateName);
                state.motion = clip;
                loadedCount++;
            }
            else
            {
                Debug.LogWarning($"[KingAnimatorSetup] File animasi tidak ditemukan di path: {clipPath}");
            }
        }

        // 4. Cari GameObject TheKing di scene untuk otomatis dipasangi controller baru ini
        GameObject kingObj = GameObject.Find("TheKing");
        if (kingObj != null)
        {
            Animator animator = kingObj.GetComponentInChildren<Animator>();
            if (animator == null)
            {
                animator = kingObj.GetComponent<Animator>();
            }

            if (animator != null)
            {
                animator.runtimeAnimatorController = controller;
                EditorUtility.SetDirty(animator);
                Debug.Log($"[KingAnimatorSetup] Berhasil memasang TheKingController ke Animator pada {kingObj.name}");
            }
            else
            {
                Debug.LogWarning("[KingAnimatorSetup] GameObject TheKing ditemukan, tetapi tidak memiliki komponen Animator!");
            }
        }
        else
        {
            Debug.Log("[KingAnimatorSetup] GameObject 'TheKing' tidak aktif atau tidak ditemukan di scene saat ini.");
        }

        // 5. Matikan Loop Time untuk Attack Aarakocra secara otomatis
        string[] aarakocraAttacks = {
            "Assets/Sprites/MMDevelopers/Wooden Arakocra/Art/Animations/Wooden Aarakocra Attack 1Animation.anim",
            "Assets/Sprites/MMDevelopers/Wooden Arakocra/Art/Animations/Wooden Aarakocra Attack 2 Animation.anim"
        };
        foreach (string aPath in aarakocraAttacks)
        {
            AnimationClip aClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(aPath);
            if (aClip != null)
            {
                SerializedObject serializedClip = new SerializedObject(aClip);
                SerializedProperty loopTimeProp = serializedClip.FindProperty("m_AnimationClipSettings.m_LoopTime");
                if (loopTimeProp != null)
                {
                    loopTimeProp.boolValue = false;
                    serializedClip.ApplyModifiedProperties();
                    EditorUtility.SetDirty(aClip);
                }
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("King Animator Setup", 
            $"Animator Controller berhasil dibuat dengan {loadedCount} clip animasi!\n" +
            (kingObj != null ? "Berhasil dipasang langsung ke Animator TheKing di Scene." : "Harap pasang secara manual ke Animator TheKing karena objek tidak aktif/ditemukan di scene saat ini."), 
            "OK");
    }
}
#endif
