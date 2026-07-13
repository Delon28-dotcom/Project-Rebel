#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class WizardAnimatorSetup : Editor
{
    [MenuItem("Tools/Setup Wizard Animator")]
    public static void Setup()
    {
        string path = "Assets/Animations/EvilWizardEnemyController.controller";
        
        // 1. Buat Animator Controller baru (atau timpa jika sudah ada)
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        
        // 2. Dapatkan state machine dari base layer pertama (index 0)
        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;

        // 3. Petakan klip animasi asli ke nama state FSM yang ringkas
        var animMapping = new (string clipPath, string stateName)[]
        {
            ("Assets/Sprites/Evil Wizard 2/Animations/Idle.anim", "Idle"),
            ("Assets/Sprites/Evil Wizard 2/Animations/Run.anim", "Run"),
            ("Assets/Sprites/Evil Wizard 2/Animations/Attack1.anim", "Attack1"),
            ("Assets/Sprites/Evil Wizard 2/Animations/Attack2.anim", "Attack2"),
            ("Assets/Sprites/Evil Wizard 2/Animations/Death.anim", "Death"),
            ("Assets/Sprites/Evil Wizard 2/Animations/Idle.anim", "Take Hit") // Gunakan Idle jika Take Hit tidak ada
        };
        
        int loadedCount = 0;

        foreach (var mapping in animMapping)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(mapping.clipPath);

            if (clip != null)
            {
                // Nonaktifkan Loop Time untuk Attack, Death, dan Take Hit
                // agar animasinya tidak berulang terus-menerus (looping)
                if (mapping.stateName.StartsWith("Attack") || mapping.stateName == "Death" || mapping.stateName == "Take Hit")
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
                Debug.LogWarning($"[WizardAnimatorSetup] File animasi tidak ditemukan di path: {mapping.clipPath}");
            }
        }

        // 4. Cari GameObject wizard di scene untuk otomatis dipasangi controller baru ini
        GameObject wizardObj = GameObject.Find("wizard");
        if (wizardObj != null)
        {
            Animator animator = wizardObj.GetComponentInChildren<Animator>();
            if (animator == null)
            {
                animator = wizardObj.GetComponent<Animator>();
            }

            if (animator != null)
            {
                animator.runtimeAnimatorController = controller;
                EditorUtility.SetDirty(animator);
                Debug.Log($"[WizardAnimatorSetup] Berhasil memasang EvilWizardEnemyController ke Animator pada {wizardObj.name}");
            }
            else
            {
                Debug.LogWarning("[WizardAnimatorSetup] GameObject wizard ditemukan, tetapi tidak memiliki komponen Animator!");
            }

            // Otomatis rapikan CapsuleCollider2D agar sejajar dengan kaki dan tinggi tubuh wizard
            CapsuleCollider2D col = wizardObj.GetComponent<CapsuleCollider2D>();
            if (col != null)
            {
                col.offset = new Vector2(0f, -0.3f); // Geser offset ke bawah untuk mengangkat kaki dari tanah
                col.size = new Vector2(0.5f, 1.7f); // Ukuran yang pas untuk membungkus tubuh wizard saat membungkuk/idle
                col.direction = CapsuleDirection2D.Vertical;
                EditorUtility.SetDirty(col);
                Debug.Log($"[WizardAnimatorSetup] Berhasil merapikan CapsuleCollider2D pada {wizardObj.name}");
            }
        }
        else
        {
            Debug.Log("[WizardAnimatorSetup] GameObject 'wizard' tidak aktif atau tidak ditemukan di scene saat ini.");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Wizard Animator Setup", 
            $"Animator Controller berhasil dibuat dengan {loadedCount} clip animasi!\n" +
            (wizardObj != null ? "Berhasil dipasang langsung ke Animator wizard di Scene." : "Harap pasang secara manual ke Animator wizard karena objek tidak aktif/ditemukan di scene."), 
            "OK");
    }
}
#endif
