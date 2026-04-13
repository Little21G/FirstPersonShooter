using Unity.Netcode;
using UnityEngine;

public class GrenadeProjectile : NetworkBehaviour
{
    public float delay = 3f;
    public float explosionRadius = 7f;
    public float damage = 75f;
    public float explosionForce = 700f;
    public GameObject explosionVFX; // Assign your Explosion Prefab here

    void Start()
    {
        // Only the Server should handle the timer logic for the grenade
        if (IsServer)
        {
            Invoke(nameof(Explode), delay);
        }
    }

    void Explode()
    {
        // 1. Tell all clients to show the explosion effect
        SpawnExplosionClientRpc(transform.position);

        // 2. Server performs physics and damage calculation
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider nearby in colliders)
        {
            Rigidbody rb = nearby.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);

            PlayerHealth player = nearby.GetComponentInParent<PlayerHealth>();
            if (player != null)
                player.TakeDamageServerRpc(damage * 0.25f); // Use RPC to modify health
        }

        // 3. Despawn this grenade from the network
        GetComponent<NetworkObject>().Despawn();
    }

    [ClientRpc]
    void SpawnExplosionClientRpc(Vector3 position)
    {
        // This runs on every player's computer
        if (explosionVFX != null)
            Instantiate(explosionVFX, position, Quaternion.identity);
    }
}