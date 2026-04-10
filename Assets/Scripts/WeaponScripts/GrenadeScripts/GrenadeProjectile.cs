using UnityEngine;

public class GrenadeProjectile : MonoBehaviour
{
    public float delay = 3f;
    public float explosionRadius = 5f;
    public float damage = 75f;
    public GameObject explosionVFX; // Drag your ExplosionEffect prefab here in the Inspector

    void Start()
    {
        // Start the timer to explode the moment it is spawned
        Invoke(nameof(Explode), delay);
    }

    void Explode()
    {
        // 1. Play visuals: Spawns the effect at the grenade's current position
        if (explosionVFX != null) 
        {
            Instantiate(explosionVFX, transform.position, transform.rotation);
        }

        // 2. Find everything within the blast radius
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider nearby in colliders)
        {
            // --- PLAYER DAMAGE (Self-Damage at 25%) ---
            // GetComponentInParent finds the script even if the blast hits your feet/collider
            PlayerHealth player = nearby.GetComponentInParent<PlayerHealth>();
            if (player != null)
            {
                // Multiplies the base damage by 0.25 to meet the 25% requirement
                player.TakeDamage(damage * 0.25f);
            }

            // --- ENEMY DAMAGE (100%) ---
            EnemyHealth enemy = nearby.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        // 3. Destroy the grenade object
        Destroy(gameObject);
    }
}