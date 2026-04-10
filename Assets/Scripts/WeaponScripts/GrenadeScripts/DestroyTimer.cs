using UnityEngine;
public class DestroyTimer : MonoBehaviour {
    void Start() { Destroy(gameObject, 0.5f); } // Disappears after half a second
}