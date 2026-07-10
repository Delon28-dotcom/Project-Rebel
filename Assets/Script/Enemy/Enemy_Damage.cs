using UnityEngine;

public class Enemy_Damage : MonoBehaviour
{
    [Header("References")]
    public Animator anim;
    public Health health;
    
    // Referensi tambahan untuk mematikan fungsi musuh saat mati
    private Collider2D _collider;
    private Enemy _enemyAI; 
    private Rigidbody2D _rb;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        _enemyAI = GetComponent<Enemy>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        if (health != null)
        {
            // Berlangganan event pemancar sinyal
            health.OnDamaged += HandleDamage;
            health.OnDeath += HandleDeath; 
        }
        else
        {
            Debug.LogWarning($"Skrip Health belum dimasukkan ke {gameObject.name}!");
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDamaged -= HandleDamage;
            health.OnDeath -= HandleDeath; 
        }
    }

    // KOREKSI MUTLAK: Fungsi ini HARUS memiliki (Vector2 sourcePosition) 
    // agar cocok dengan Action<Vector2> di Health.cs
    private void HandleDamage(Vector2 sourcePosition)
    {
        // 1. Kalkulasi dari mana arah pukulan datang (Kanan = 1, Kiri = -1)
        int knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;

        // 2. Lempar kontrol ke DamagedState agar AI terpental dan memutar animasi secara otomatis!
        if (_enemyAI != null && _enemyAI.StateMachine != null)
        {
            _enemyAI.StateMachine.ChangeState(new DamagedState(_enemyAI, knockbackDir));
        }
    }

    // KOREKSI MUTLAK: Tambahkan parameter (Vector2 sourcePosition) di sini!
    // Meskipun musuh tidak menggunakannya untuk terpental, ia wajib menerimanya agar tidak error CS0123.
    private void HandleDeath(Vector2 sourcePosition)
    {
        // Logika kematian Anda yang sangat rapi dan aman!
        
        if (_enemyAI != null && !string.IsNullOrEmpty(_enemyAI.enemyID))
        {
            WorldStateManager stateManager = ServiceLocator.Get<WorldStateManager>(false);
            if (stateManager != null)
            {
                stateManager.SaveState(_enemyAI.enemyID);
            }
        }

        // 1. Matikan otak AI agar tidak mencoba mengejar pemain saat sedang sekarat
        if (_enemyAI != null) 
            _enemyAI.enabled = false;

        // 2. Matikan collider agar pemain bisa berjalan melewati mayatnya
        if (_collider != null) 
            _collider.enabled = false;

        // 3. Hentikan momentum fisik seketika
        if (_rb != null)
        {
            _rb.linearVelocity = Vector2.zero;
            _rb.gravityScale = 0; 
        }

        // 4. Memulai animasi mati
        if (anim != null)
        {
            anim.SetTrigger("isDeath"); 
        }
    }

    // --- FUNGSI KHUSUS UNTUK ANIMATION EVENT ---
    public void DestroySelf()
    {
        Destroy(gameObject); 
    }
}