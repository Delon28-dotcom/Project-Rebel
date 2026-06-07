using UnityEngine;

[CreateAssetMenu(menuName = "Enemy", fileName = "EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    [Header("General")]
    public float turnThreshold = 0.5f; // Jarak musuh berhenti agar tidak bolak-balik terlalu dekat

    [Header("Movement")]
    public float patrolSpeed = 5f;

    [Header("Patrol Specific Data")]
    public float groundCheckDistance = 1f;
    public float wallCheckDistance = 0.5f;
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    [Header("Chase Values")]
    public float chaseSpeed = 7f;
    public float chaseRange = 5f;
    public LayerMask targetLayer; // Layer Pemain
}