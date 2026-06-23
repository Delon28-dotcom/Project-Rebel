using UnityEngine;

public class Combat : MonoBehaviour
{
    public Player player;

    [Header("Attack Settings")]
    public int damage = 2;
    public float attackRadius = 0.5f;
    public Transform attackPoint;
    public LayerMask enemyLayer;
    
    [Tooltip("Waktu tunggu sebelum bisa memulai combo baru setelah tebasan terakhir")]
    public float attackCooldown = 1.0f; 

    [Header("Visual Effects")]
    [Tooltip("Masukkan Animator dari objek Hit Effects (anak dari Player) ke sini")]
    public Animator hitEffectsAnim; 

    private float nextAttackTime;

    // Digunakan oleh IdleState & MoveState untuk mengecek apakah boleh memulai combo baru
    public bool CanAttack => Time.time >= nextAttackTime;

    // Fungsi ini dipanggil oleh Animation Event saat pedang mengayun
    public void Attack()
    {
        // Perbarui waktu cooldown setiap kali pedang diayunkan
        nextAttackTime = Time.time + attackCooldown;

        // Deteksi musuh dalam jangkauan tebasan
        Collider2D enemy = Physics2D.OverlapCircle(attackPoint.position, attackRadius, enemyLayer);

        if (enemy != null)
        {
            // Mainkan animasi Hit Effect dari video
            if (hitEffectsAnim != null)
            {
                hitEffectsAnim.Play("HitFX"); // Pastikan nama state animasi efek Anda adalah "HitFX"
            }

            Health enemyHealth = enemy.gameObject.GetComponent<Health>();
            
            if (enemyHealth != null)
            {
                // KOREKSI MUTLAK: Tambahkan transform.position sebagai parameter kedua.
                // Ini mengirimkan koordinat Player ke musuh untuk kalkulasi arah terpental (Knockback).
                enemyHealth.ChangeHealth(-damage, transform.position);
            }
        }
    }

    public void AttackAnimationFinished()
    {
        player.AttackAnimationFinished();
    }
}