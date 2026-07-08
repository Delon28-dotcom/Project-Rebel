using UnityEngine;
using System.Collections;

public class WaterTrapTimer : MonoBehaviour
{
    [Header("Visual Object Setups")]
    [SerializeField] private GameObject emptyPipeObject;
    [SerializeField] private GameObject waterHazardObject;

    [Header("Mekanik Waktu Jebakan")]
    [Tooltip("Berapa lama pipa dalam kondisi KOSONG / AMAN")]
    [SerializeField] private float emptyDuration = 1f;
    
    [Tooltip("Berapa lama air MENYEMBUR / BERBAHAYA. Isi 0.5 agar player wajib dash!")]
    [SerializeField] private float waterDuration = 3f;

    private void Awake()
    {
        // Otomatisasi status awal saat game dimulai
        emptyPipeObject.SetActive(true);
        waterHazardObject.SetActive(false);
    }

    private void Start()
    {
        // Memulai siklus waktu jebakan
        StartCoroutine(TrapCycleRoutine());
    }

    private IEnumerator TrapCycleRoutine()
    {
        while (true)
        {
            // FASE 1: Pipa Kosong (Aman)
            emptyPipeObject.SetActive(true);
            waterHazardObject.SetActive(false);
            yield return new WaitForSeconds(emptyDuration);

            // FASE 2: Semburan Air (Bahaya)
            emptyPipeObject.SetActive(false);
            waterHazardObject.SetActive(true);
            yield return new WaitForSeconds(waterDuration);
        }
    }
}