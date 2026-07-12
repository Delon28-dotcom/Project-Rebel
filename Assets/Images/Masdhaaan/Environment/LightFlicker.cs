using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    private Light lightComp;
    private float randomSeed;

    [Header("Pengaturan Intensitas")]
    public float minIntensity = 1f;
    public float maxIntensity = 5f;
    
    [Header("Kecepatan Kedip")]
    public float speed = 2f;

    [Header("Mode Cahaya")]
    [Tooltip("Centang untuk efek lilin/api bergetar. Hapus centang untuk efek redup-terang halus.")]
    public bool modeLilin = false;

    void Start()
    {
        // Mengambil komponen lampu 3D
        lightComp = GetComponent<Light>();
        
        // Memberikan angka acak di awal agar kedipan tiap lampu tidak barengan
        randomSeed = Random.Range(0f, 100f); 
    }

    void Update()
    {
        if (lightComp == null) return;

        if (modeLilin)
        {
            // Mode Lilin: Menggunakan PerlinNoise untuk getaran cahaya yang tidak beraturan
            float noise = Mathf.PerlinNoise(randomSeed, Time.time * speed);
            lightComp.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        }
        else
        {
            // Mode Napas: Menggunakan PingPong untuk redup-terang yang sangat halus (looping)
            float pingPong = Mathf.PingPong(Time.time * speed, 1f);
            lightComp.intensity = Mathf.Lerp(minIntensity, maxIntensity, pingPong);
        }
    }
}