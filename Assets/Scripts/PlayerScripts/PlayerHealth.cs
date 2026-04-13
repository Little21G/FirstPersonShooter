using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    public NetworkVariable<float> currentHealth = new NetworkVariable<float>(100f);

    // The new, modern way to define a ServerRpc in NGO
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void TakeDamageServerRpc(float damageAmount)
    {
        // Now only the server executes this code
        currentHealth.Value -= damageAmount;

        if (currentHealth.Value <= 0)
        {
            // Handle death logic on the server here
        }
    }
}