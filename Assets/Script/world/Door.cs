using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private string targetScene;
    [SerializeField] private string spawnID;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            RoomTransitionManager manager = ServiceLocator.Get<RoomTransitionManager>(false);

            if (manager != null)
            {
                manager.EnterRoom(targetScene, spawnID);
            }
        }
    }
}