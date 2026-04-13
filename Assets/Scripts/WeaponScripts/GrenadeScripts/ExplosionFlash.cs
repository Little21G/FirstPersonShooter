using UnityEngine;

public class ExplosionFlash : MonoBehaviour
{
    private Light _light;
    void Start() { _light = GetComponent<Light>(); }
    void Update() { _light.intensity = Mathf.Lerp(_light.intensity, 0, Time.deltaTime * 10f); }
}