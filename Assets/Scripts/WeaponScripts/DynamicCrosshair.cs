using UnityEngine;

public class DynamicCrosshair : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private RectTransform leftLine;
    [SerializeField] private RectTransform rightLine;
    [SerializeField] private RectTransform bottomLine;
    [SerializeField] private RectTransform topLine;
    private RectTransform _container; // The main folder

    [Header("Spread Settings")]
    [SerializeField] private float idleSpread = 10f;     // Tighter default accuracy
    [SerializeField] private float aimSpread = 5f;       // Pinpoint accuracy
    [SerializeField] private float sprintSpread = 80f;   // Massive bloom when sprinting
    [SerializeField] private float jumpSpread = 100f;    // Maximum bloom in the air
    
    [Header("Smoothing & Lag")]
    [SerializeField] private float smoothSpeed = 12f;
    [SerializeField] private float centerReturnSpeed = 5f; // How fast the crosshair re-centers

    private float _currentSpread;
    private float _targetSpread;
    private float _shootKick;
    private Vector2 _centerOffset; // Used for the "not centered" jump effect

    void Start()
    {
        _currentSpread = idleSpread;
        _container = GetComponent<RectTransform>(); // Grabs the Crosshair_Folder automatically
    }

    public void FireKick(float amount)
    {
        _shootKick += amount;
    }

    // Called the exact moment you leave the ground
    public void ApplyJumpLag()
    {
        // Pushes the crosshair UI down by 30 pixels so it isn't centered
        _centerOffset = new Vector2(0, -30f); 
    }

    public void UpdateCrosshair(bool isAiming, bool isSprinting, bool isJumping)
    {
        if (isAiming) 
            _targetSpread = aimSpread;
        else if (isJumping) 
            _targetSpread = jumpSpread;
        else if (isSprinting) 
            _targetSpread = sprintSpread;
        else 
            _targetSpread = idleSpread; 
    }

    void Update()
    {
        // 1. Spread Math
        _currentSpread = Mathf.Lerp(_currentSpread, _targetSpread, Time.deltaTime * smoothSpeed);
        _shootKick = Mathf.Lerp(_shootKick, 0, Time.deltaTime * smoothSpeed);
        float totalSpread = _currentSpread + _shootKick;

        // 2. Apply to Lines
        if (leftLine) leftLine.anchoredPosition = new Vector2(-totalSpread, 0);
        if (rightLine) rightLine.anchoredPosition = new Vector2(totalSpread, 0);
        if (bottomLine) bottomLine.anchoredPosition = new Vector2(0, -totalSpread);
        if (topLine) topLine.anchoredPosition = new Vector2(0, totalSpread);

        // 3. Container Lag Math (Smoothly return the whole crosshair to the center of the screen)
        if (_container != null)
        {
            _centerOffset = Vector2.Lerp(_centerOffset, Vector2.zero, Time.deltaTime * centerReturnSpeed);
            _container.anchoredPosition = _centerOffset;
        }
    }
}