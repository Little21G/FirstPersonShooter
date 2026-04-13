using Unity.Netcode.Components;
using UnityEngine;

// This script forces the NetworkTransform to be updated by the owner 
// rather than just the server, which is the secret to "snappy" movement.
[RequireComponent(typeof(NetworkTransform))]
public class CustomClientNetworkTransform : NetworkTransform
{
    protected override bool OnIsServerAuthoritative()
    {
        // By returning false, we tell Netcode that the Client (the owner) 
        // is allowed to dictate its own position.
        return false;
    }
}