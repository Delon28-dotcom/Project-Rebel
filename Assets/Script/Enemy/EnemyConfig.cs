using UnityEngine;

[CreateAssetMenu(menuName = "Enemy", fileName = "New Enemy Config")]
public class EnemyConfig : ScriptableObject
{
    [Header("General")]
    // Tetap pertahankan jika digunakan untuk toleransi transisi pergerakan dasar
    public float turnThreshold = 0.5f; 

    [Header("Movement")]
    public float patrolSpeed = 5f;

    [Header("Patrol Specific Data")]
    public float groundCheckDistance = 1f;
    public float wallCheckDistance = 0.5f;
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    [Header("Chase & Combat Values")]
    public float chaseSpeed = 7f;
    public float chaseRange = 5f; // Radius awal mata musuh mendeteksi pemain
    
    // VARIABEL BARU: Memisahkan jarak berhenti/serang dari turnThreshold
    [Tooltip("Jarak musuh berhenti mengejar dan siap masuk ke fase penyerangan atau diam")]
    public float stopDistance = 1.2f; 
    
    public LayerMask targetLayer; // Layer Pemain

    [Header("Combat Values")]
    [Tooltip("Waktu yang dibutuhkan untuk menyelesaikan 1 animasi serangan penuh sebelum bisa pindah state")]
    public float attackCooldown = 1.0f; // Sesuaikan dengan durasi animasi pedang musuh Anda

    [Header("Melee Combat Settings")]
    public float meleeRange = 0.5f;      // Radius tebasan pedang       // Layer pemain (Player)
    public int meleeDamage = 2;         // Besar damage yang diberikan
    public float meleeCooldown = 1;     // Waktu cooldown antar serangan melee

    [Header("Damaged Settings")]
    public float knockbackDuration = 0.2f;
    public float knockbackForce = 10f; // Di video 30, ubah di Inspector jika kurang kuat
}   