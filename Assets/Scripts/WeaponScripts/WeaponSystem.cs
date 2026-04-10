using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class WeaponSystem : MonoBehaviour
{
    [Header("Gun Stats")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private float range = 100f;

    [Header("Ammo & Reloading")]
    [SerializeField] private int clipSize = 30;
    [SerializeField] private int totalExtraAmmo = 90;
    [SerializeField] private float reloadTime = 2.0f;

    [Header("ADS Settings")]
    [SerializeField] private Vector3 adsPosition; 
    [SerializeField] private float adsZoomFOV = 40f;      
    [SerializeField] private float adsSpeed = 12f;        

    [Header("Crosshair Feedback")]
    [SerializeField] private DynamicCrosshair crosshair; 
    [SerializeField] private float crosshairShootKick = 15f;
    [SerializeField] private float jumpEffectDelay = 0.2f;

    [Header("VFX & Juice")]
    [SerializeField] private ParticleSystem muzzleFlash;    
    [SerializeField] private GameObject impactPrefab;       
    [SerializeField] private float swayAmount = 1.5f;
    [SerializeField] private float swaySmoothing = 10f;

    private int _currentAmmo;
    private int _currentReserve;
    private bool _isReloading = false;
    private bool _isAiming = false;
    
    private bool _isJumpingDelayed = false;
    private Coroutine _jumpCoroutine;

    private float _nextTimeToFire = 0f;
    private float _defaultFOV;

    private Camera _cam;
    private Vector2 _lookInput;
    private Vector3 _initialPos;
    private CharacterController _controller;

    void Awake()
    {
        _cam = GetComponentInParent<Camera>();
        _controller = GetComponentInParent<CharacterController>();
        _initialPos = transform.localPosition;
        if (_cam != null) _defaultFOV = _cam.fieldOfView;
        
        _currentAmmo = clipSize;
        _currentReserve = totalExtraAmmo;
    }

    void Start()
    {
        UpdateUI(); 
    }

    // RESTORED FIX: Forces the UI to update when pulling out the gun!
    void OnEnable()
    {
        UpdateUI();
    }

    void Update()
    {
        HandleSway();
        HandleADS();
        UpdateCrosshairLogic();
    }

    private void UpdateUI()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateAmmoDisplay(_currentAmmo, _currentReserve);
        }
    }

    private void UpdateCrosshairLogic()
    {
        if (crosshair == null) return;

        bool isMoving = _controller != null && _controller.velocity.magnitude > 0.1f;
        bool isSprinting = isMoving && Keyboard.current.leftShiftKey.isPressed;
        
        if (_controller != null)
        {
            if (!_controller.isGrounded && _jumpCoroutine == null)
            {
                crosshair.ApplyJumpLag(); 
                _jumpCoroutine = StartCoroutine(DelayedJumpFeedback());
            }
            else if (_controller.isGrounded)
            {
                _isJumpingDelayed = false;
                if (_jumpCoroutine != null)
                {
                    StopCoroutine(_jumpCoroutine);
                    _jumpCoroutine = null;
                }
            }
        }

        crosshair.UpdateCrosshair(_isAiming, isSprinting, _isJumpingDelayed);
    }

    private IEnumerator DelayedJumpFeedback()
    {
        yield return new WaitForSeconds(jumpEffectDelay);

        if (_controller != null && !_controller.isGrounded)
        {
            _isJumpingDelayed = true;
        }

        while (true) yield return null; 
    }

    // --- INPUT ACTIONS ---
    public void OnLook(InputAction.CallbackContext context) => _lookInput = context.ReadValue<Vector2>();

    public void OnFire(InputAction.CallbackContext context)
    {
        // RESTORED FIX: The Backpack Lock!
        if (!gameObject.activeInHierarchy) return;

        if (context.performed && Time.time >= _nextTimeToFire && !_isReloading)
        {
            if (_currentAmmo > 0)
            {
                _nextTimeToFire = Time.time + fireRate;
                Shoot();
            }
            else if (_currentReserve > 0) StartReload();
        }
    }

    public void OnReload(InputAction.CallbackContext context) 
    { 
        if (!gameObject.activeInHierarchy) return; // RESTORED FIX
        if (context.performed) StartReload(); 
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        if (!gameObject.activeInHierarchy) return; // RESTORED FIX
        if (context.performed) _isAiming = true;
        if (context.canceled) _isAiming = false;
    }

    // --- CORE LOGIC ---
    private void Shoot()
    {
        _currentAmmo--;
        
        UpdateUI(); 

        if (muzzleFlash != null) muzzleFlash.Play();
        
        transform.localPosition -= Vector3.forward * 0.1f;
        if (crosshair != null) crosshair.FireKick(crosshairShootKick);

        if (Physics.Raycast(_cam.transform.position, _cam.transform.forward, out RaycastHit hit, range))
        {
            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(damage);

            if (impactPrefab != null)
            {
                GameObject impact = Instantiate(impactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                impact.transform.parent = hit.transform;
                Destroy(impact, 1.5f);
            }
        }
    }

    private void HandleADS()
    {
        Vector3 targetPos = _isAiming ? adsPosition : _initialPos;
        float targetFOV = _isAiming ? adsZoomFOV : _defaultFOV;
        
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * adsSpeed);
        if (_cam != null) _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, targetFOV, Time.deltaTime * adsSpeed);
    }

    private void StartReload()
    {
        if (!_isReloading && _currentAmmo < clipSize && _currentReserve > 0)
            StartCoroutine(ReloadSequence());
    }

    private IEnumerator ReloadSequence()
    {
        _isReloading = true;
        transform.localRotation = Quaternion.Euler(30, 0, 0); 
        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = clipSize - _currentAmmo;
        int ammoToTransfer = Mathf.Min(ammoNeeded, _currentReserve);
        _currentAmmo += ammoToTransfer;
        _currentReserve -= ammoToTransfer;
        
        UpdateUI(); 

        _isReloading = false;
    }

    private void HandleSway()
    {
        float x = _lookInput.x * swayAmount;
        float y = _lookInput.y * swayAmount;
        if (_isAiming) { x *= 0.2f; y *= 0.2f; }

        Quaternion targetRot = Quaternion.Euler(-y, x, 0);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, Time.deltaTime * swaySmoothing);
        
        if (!_isReloading && !_isAiming)
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, _initialPos, Time.deltaTime * 5f);
        }
    }
}