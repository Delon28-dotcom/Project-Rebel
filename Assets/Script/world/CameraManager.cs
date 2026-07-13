using UnityEngine;
using Unity.Cinemachine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private CinemachineCamera vcam;
    public CinemachineCamera VCam => vcam; // Akses publik untuk efek Zoom
    public Transform camTransform;

    private CinemachineConfiner2D confiner;

    private void Awake()
    {
        // KOREKSI MUTLAK: Baris inilah yang menyelamatkan kamera Anda dari kehancuran!
        DontDestroyOnLoad(gameObject);

        confiner = vcam.GetComponent<CinemachineConfiner2D>();
        ServiceLocator.Register(this);
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<CameraManager>();
    }

    public void SetConfiner(Collider2D newConfiner)
    {
        confiner.BoundingShape2D = newConfiner;
    }
}