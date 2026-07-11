using UnityEngine;
using Unity.Cinemachine; // Wajib dipanggil untuk mengakses otak Cinemachine

public class SceneCameraConfig : MonoBehaviour
{
    [Header("Pengaturan Zoom Khusus Scene Ini")]
    [SerializeField] private float targetZoomSize = 8f;   
    [SerializeField] private float defaultZoomSize = 5f;  

    // Kita tidak lagi memanggil Camera biasa, tapi Virtual Camera Cinemachine
    private CinemachineCamera vcam;

    private void Start()
    {
        // Mencari objek Cinemachine yang aktif di scene (Bootstrap)
        vcam = FindFirstObjectByType<CinemachineCamera>();

        if (vcam != null)
        {
            // Mengubah ukuran lensa dari dalam sistem Cinemachine
            vcam.Lens.OrthographicSize = targetZoomSize;
            Debug.Log($"[CameraConfig] Cinemachine di-zoom out ke: {targetZoomSize}");
        }
        else
        {
            Debug.LogWarning("[CameraConfig] CinemachineCamera tidak ditemukan!");
        }
    }

    private void OnDestroy()
    {
        if (vcam != null)
        {
            vcam.Lens.OrthographicSize = defaultZoomSize;
            Debug.Log($"[CameraConfig] Cinemachine dikembalikan ke ukuran default: {defaultZoomSize}");
        }
    }
}