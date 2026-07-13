using System.Collections;
using UnityEngine;

public class TransitionOnDeath : MonoBehaviour
{
    [Header("Transition Settings")]
    public string targetScene = "Level_2-1";
    public string spawnID = "";
    public float delayBeforeTransition = 2.5f;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
        if (health == null)
        {
            health = GetComponentInChildren<Health>();
        }
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDeath -= HandleDeath;
        }
    }

    private void HandleDeath(Vector2 sourcePosition)
    {
        StartCoroutine(TransitionRoutine());
    }

    private IEnumerator TransitionRoutine()
    {
        // Tunggu hingga durasi mati selesai agar animasi kematian bos bisa terlihat penuh secara dramatis
        yield return new WaitForSeconds(delayBeforeTransition);

        RoomTransitionManager transitionManager = ServiceLocator.Get<RoomTransitionManager>(false);
        if (transitionManager != null)
        {
            Debug.Log($"[TransitionOnDeath] Memulai perpindahan scene ke: {targetScene} di spawnID: {spawnID}");
            transitionManager.EnterRoom(targetScene, spawnID);
        }
        else
        {
            Debug.LogError($"[TransitionOnDeath] RoomTransitionManager tidak terdaftar di ServiceLocator!");
        }
    }
}
