using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkController : NetworkBehaviour
{
    // This script goes on the Player Prefab.
    // It requires a NetworkObject component on the same object.

    void Update()
    {
        // 1. IsOwner: This ensures the code only runs for the person 
        // sitting at this specific computer.
        if (!IsOwner) return;

        // 2. Now you can safely run your local movement logic
        MovePlayer();
    }

    void MovePlayer()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        transform.position += new Vector3(moveX, 0, moveZ) * Time.deltaTime * 5f;
    }
}