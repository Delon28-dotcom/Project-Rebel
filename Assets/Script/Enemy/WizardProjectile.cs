using UnityEngine;

public class WizardProjectile : MonoBehaviour
{
    public float speed = 8f;
    public int damage = 12;
    public float lifetime = 3.5f;
    public LayerMask targetLayer;

    private Vector2 direction;

    public void Setup(Vector2 dir, LayerMask targets, int dmg)
    {
        direction = dir.normalized;
        targetLayer = targets;
        damage = dmg;

        // Putar objek agar menghadap ke arah gerakan proyektil
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        // Hancurkan otomatis setelah beberapa detik jika tidak menabrak apa pun
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Hubungkan ke layer target (Player)
        if (((1 << collision.gameObject.layer) & targetLayer) != 0)
        {
            Health playerHealth = collision.GetComponentInChildren<Health>();
            if (playerHealth == null) playerHealth = collision.GetComponent<Health>();

            if (playerHealth != null)
            {
                playerHealth.ChangeHealth(-damage, transform.position);
                Debug.Log($"[Wizard Projectile] Hit Player! Deals {-damage} damage.");
            }
            Destroy(gameObject);
        }
        // Hubungkan ke Ground layer (menabrak dinding/lantai)
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") || collision.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
