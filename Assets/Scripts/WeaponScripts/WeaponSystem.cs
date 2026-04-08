using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSystem : MonoBehaviour
{
    [Header("Combat Settings")]
    public float damage = 20f;
    public float range = 100f;
    public float fireRate = 0.15f;
    private float _nextTimeToFire = 0f;

    [Header("Effects")]
    public GameObject impactPrefab; // Drag a small cube or spark prefab here
    public float swayAmount = 1.5f;
    public float swaySmoothing = 10f;

    private Camera _cam;
    private Vector2 _lookInput;

    void Awake() => _cam = GetComponentInParent<Camera>();

    void Update() => HandleSway();

    public void OnLook(InputAction.CallbackContext context) => _lookInput = context.ReadValue<Vector2>();

    public void OnFire(InputAction.CallbackContext context)
    {
        // Fires only when button is pressed and cooldown is over
        if (context.performed && Time.time >= _nextTimeToFire)
        {
            _nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;
        // The Raycast acts as the bullet path
        if (Physics.Raycast(_cam.transform.position, _cam.transform.forward, out hit, range))
        {
            Debug.Log($"Hit: {hit.transform.name}");

            // CHECK FOR HEALTH: We look for the EnemyHealth component on what we hit
            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            // VISUAL FEEDBACK: Spawn a 'hit' effect at the point of impact
            if (impactPrefab != null)
            {
                GameObject spark = Instantiate(impactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(spark, 1f); // Cleanup
            }

            // PHYSICS FEEDBACK: If it has a Rigidbody, push it back
            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * 10f, ForceMode.Impulse);
            }
        }
    }

    void HandleSway()
    {
        float x = _lookInput.x * swayAmount;
        float y = _lookInput.y * swayAmount;
        Quaternion targetRot = Quaternion.Euler(-y, x, 0);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, Time.deltaTime * swaySmoothing);
    }
}