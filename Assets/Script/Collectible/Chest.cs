using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Chest : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator anim;
    
    [Header("Chest Settings")]
    [SerializeField] private float spawnDelay = 0.2f;
    [SerializeField] private float launchForce = 16f; 
    [SerializeField] private GameObject lootPrefab; 
    
    [SerializeField] private List<CollectibleSO> lootTable = new List<CollectibleSO>();

    [Header("Persistence")]
    [SerializeField] private string chestID;

    private PlayerInput playerInput;
    private bool isOpened = false;

    private void Start()
    {
        WorldStateManager stateManager = ServiceLocator.Get<WorldStateManager>(false);
        if (stateManager != null && !string.IsNullOrEmpty(chestID) && stateManager.HasState(chestID))
        {
            isOpened = true;
            if (anim != null)
            {
                anim.Play("ChestOpen", 0, 1.0f);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Mencari PlayerInput tidak hanya di objek yang disentuh, tapi juga di induknya (berjaga-jaga jika kolider ada di anak objek)
        PlayerInput input = collision.GetComponentInParent<PlayerInput>();
        if (input != null)
        {
            playerInput = input;
            Debug.Log("Pemain BERHASIL masuk area peti!"); // Pesan ini akan muncul di Console
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerInput input = collision.GetComponentInParent<PlayerInput>();
        if (input != null && input == playerInput)
        {
            playerInput = null;
            Debug.Log("Pemain MENINGGALKAN area peti.");
        }
    }

    private void Update()
    {
        if (isOpened || playerInput == null) return;

        // Mendeteksi tombol Panah Atas (dari sumbu Y pada input Move)
        Vector2 moveInput = playerInput.actions["Move"].ReadValue<Vector2>();
        bool pressUp = moveInput.y > 0.5f; // Naikkan threshold sedikit agar lebih presisi

        // Mendeteksi tombol E (Interact)
        bool pressInteract = playerInput.actions["Interact"].WasPressedThisFrame();

        // Fallback Gamepad: Tombol A/Cross (buttonSouth) atau X/Square (buttonWest)
        bool gamepadInteract = UnityEngine.InputSystem.Gamepad.current != null && 
            (UnityEngine.InputSystem.Gamepad.current.buttonSouth.wasPressedThisFrame || 
             UnityEngine.InputSystem.Gamepad.current.buttonWest.wasPressedThisFrame);

        if (pressUp || pressInteract || gamepadInteract)
        {
            Debug.Log("Peti menerima perintah BUKA!");
            StartCoroutine(OpenChestRoutine());
        }
    }

    private IEnumerator OpenChestRoutine()
    {
        isOpened = true; 

        WorldStateManager stateManager = ServiceLocator.Get<WorldStateManager>(false);
        if (stateManager != null && !string.IsNullOrEmpty(chestID))
        {
            stateManager.SaveState(chestID);
        }

        if (anim != null)
        {
            anim.Play("ChestOpen"); 
        }

        yield return new WaitForSeconds(spawnDelay);

        foreach (CollectibleSO loot in lootTable)
        {
            if (lootPrefab == null) continue;

            GameObject newLootObj = Instantiate(lootPrefab, transform.position, Quaternion.identity);
            
            Loot newLoot = newLootObj.GetComponent<Loot>();
            if(newLoot != null)
            {
                newLoot.Initialize(loot);
            }

            Rigidbody2D rb = newLootObj.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 direction = new Vector2(Random.Range(-0.2f, 0.2f), 1f).normalized;
                rb.AddForce(direction * launchForce, ForceMode2D.Impulse);
            }

            yield return new WaitForSeconds(spawnDelay);
        }
    }
}