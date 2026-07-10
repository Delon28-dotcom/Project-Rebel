using UnityEngine;
using Unity.Cinemachine;

public class CameraManager : MonoBehaviour
{
    // 1. Ubah CinemachineVirtualCamera menjadi CinemachineCamera untuk menghilangkan warning kuning
    [SerializeField] private CinemachineCamera vcam;
    public Transform camTransform;

    private CinemachineConfiner2D confiner;

    private void Awake()
    {
        confiner = vcam.GetComponent<CinemachineConfiner2D>();
        ServiceLocator.Register(this);
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<CameraManager>();
    }

    public void SetConfiner(Collider2D newConfiner)
    {
        // 2. Ubah m_BoundingShape2D menjadi BoundingShape2D untuk menghilangkan error merah
        confiner.BoundingShape2D = newConfiner;
    }
}