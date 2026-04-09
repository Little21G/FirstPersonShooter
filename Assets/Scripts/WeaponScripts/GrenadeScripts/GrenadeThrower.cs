using UnityEngine;
using UnityEngine.InputSystem;

public class GrenadeThrower : MonoBehaviour
{
    [Header("Throw Settings")]
    public GameObject grenadePrefab;
    public Transform throwPoint;
    public float throwForce = 15f;
    public float upwardForce = 2f;
    public float throwCooldown = 1.5f;
    
    [Header("Ammo")]
    public int maxGrenades = 5;
    private int _currentGrenades;
    private float _nextThrowTime = 0f;

    void Awake()
    {
        _currentGrenades = maxGrenades;
    }

    // NEW: This runs automatically every time you switch to this weapon (Pressing '2')
    void OnEnable() 
    {
        UpdateUI();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        // Only allow throwing if THIS weapon is active, the button was pressed, and cooldown is met
        if (gameObject.activeInHierarchy && context.performed && Time.time >= _nextThrowTime)
        {
            if (_currentGrenades > 0) ThrowGrenade();
        }
    }

    void ThrowGrenade()
    {
        _nextThrowTime = Time.time + throwCooldown;
        _currentGrenades--;
        
        // Update the ammo text instantly!
        UpdateUI(); 

        // Spawn the grenade and get its physics component
        GameObject grenade = Instantiate(grenadePrefab, throwPoint.position, throwPoint.rotation);
        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        
        if (rb != null)
        {
            // Throw it forward and slightly upward
            Vector3 forceToAdd = throwPoint.forward * throwForce + throwPoint.up * upwardForce;
            rb.AddForce(forceToAdd, ForceMode.VelocityChange);
        }
    }

    private void UpdateUI()
    {
        if (UIManager.Instance != null)
        {
            // Displays: "5 / 5" for your grenades
            UIManager.Instance.UpdateAmmoDisplay(_currentGrenades, maxGrenades);
        }
    }
}