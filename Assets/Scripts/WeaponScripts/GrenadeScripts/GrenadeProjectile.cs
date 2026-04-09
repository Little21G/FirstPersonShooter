using UnityEngine;

public class GrenadeProjectile : MonoBehaviour
{
    public float delay = 3f;
    public float explosionRadius = 5f;
    public float damage = 75f;
    public GameObject explosionVFX; // Optional: Drag a particle system here later

    void Start()
    {
        // Start the timer to explode the moment it is spawned
        Invoke(nameof(Explode), delay);
    }

    void Explode()
    {
        // 1. Play visuals
        if (explosionVFX != null) Instantiate(explosionVFX, transform.position, transform.rotation);

        // 2. Find all enemies within the blast radius using an invisible sphere
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider nearby in colliders)
        {
            // If the object has your EnemyHealth script, blow it up!
            EnemyHealth enemy = nearby.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        // 3. Destroy the grenade object
        Destroy(gameObject);
    }
}