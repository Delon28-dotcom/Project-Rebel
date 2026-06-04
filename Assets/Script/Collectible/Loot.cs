using System.Collections;
using UnityEngine;
using TMPro; 

public class Loot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Animator anim;
    [SerializeField] private TextMeshProUGUI itemMessageText;

    [Header("Settings")]
    [SerializeField] private float collectDelay = 0.5f; 

    private CollectibleSO collectibleSO; 
    private Player playerInZone;
    private bool canBeCollected = false; 

    public void Initialize(CollectibleSO newCollectible)
    {
        collectibleSO = newCollectible;
        
        if (sr != null && collectibleSO.itemSprite != null)
        {
            sr.sprite = collectibleSO.itemSprite;
        }

        StartCoroutine(EnableCollection());
    }

    private IEnumerator EnableCollection()
    {
        // 1. Tunggu waktu kebal selesai
        yield return new WaitForSeconds(collectDelay);
        canBeCollected = true; 

        // 2. CEK ULANG: Jika pemain ternyata sudah berdiam diri di dalam radar, langsung eksekusi!
        if (playerInZone != null)
        {
            CollectItem();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Cari script Player, baik di objek itu maupun anak/induknya
        Player player = collision.GetComponentInParent<Player>();
        if (player != null)
        {
            playerInZone = player; // Catat bahwa pemain ada di dalam radar

            // Jika sudah boleh diambil, langsung ambil
            if (canBeCollected)
            {
                CollectItem();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Player player = collision.GetComponentInParent<Player>();
        if (player != null && player == playerInZone)
        {
            playerInZone = null; // Hapus catatan jika pemain pergi
        }
    }

    private void CollectItem()
    {
        if (playerInZone == null || collectibleSO == null || !canBeCollected) return;

        canBeCollected = false; 
        
        collectibleSO.Collect(playerInZone);

        if (itemMessageText != null)
        {
            itemMessageText.text = "Found " + collectibleSO.itemName + "!";
        }

        if (anim != null)
        {
            anim.Play("CollectLoot"); 
        }

        Destroy(gameObject, 1f);
    }
}