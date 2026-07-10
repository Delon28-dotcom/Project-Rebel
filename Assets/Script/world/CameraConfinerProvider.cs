using UnityEngine;

public class CameraConfinerProvider : MonoBehaviour
{
    public Collider2D confiner;

    private void Awake()
    {
        ServiceLocator.Register(this);
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<CameraConfinerProvider>();
    }
}