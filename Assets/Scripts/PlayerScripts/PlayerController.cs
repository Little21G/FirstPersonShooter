using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float crouchSpeed = 3f;
    public float jumpForce = 5f;
    public float gravity = -19.62f;

    [Header("Looking")]
    public float mouseSensitivity = 0.1f;
    public float upperLookLimit = -90f;
    public float lowerLookLimit = 90f;

    [Header("Crouch Logic")]
    public float standingHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSmoothTime = 10f;

    private CharacterController _controller;
    private Camera _cam;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private Vector3 _velocity;
    private float _xRotation = 0f;
    private bool _isSprinting;
    private bool _isCrouching;

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _cam = GetComponentInChildren<Camera>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. Rotation/Looking
        float mouseX = _lookInput.x * mouseSensitivity;
        float mouseY = _lookInput.y * mouseSensitivity;
        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, upperLookLimit, lowerLookLimit);
        _cam.transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // 2. Movement logic
        if (_controller.isGrounded && _velocity.y < 0) _velocity.y = -2f;

        float currentSpeed = _isCrouching ? crouchSpeed : (_isSprinting ? sprintSpeed : walkSpeed);
        Vector3 move = transform.right * _moveInput.x + transform.forward * _moveInput.y;
        _controller.Move(move * currentSpeed * Time.deltaTime);

        // 3. Gravity
        _velocity.y += gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);

        // 4. Smooth Crouch
        float targetHeight = _isCrouching ? crouchHeight : standingHeight;
        _controller.height = Mathf.Lerp(_controller.height, targetHeight, Time.deltaTime * crouchSmoothTime);
    }

    // New Input System Events
    public void OnMove(InputAction.CallbackContext context) => _moveInput = context.ReadValue<Vector2>();
    public void OnLook(InputAction.CallbackContext context) => _lookInput = context.ReadValue<Vector2>();
    public void OnJump(InputAction.CallbackContext context) 
    {
        if (context.started && _controller.isGrounded) _velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
    }
    public void OnSprint(InputAction.CallbackContext context) => _isSprinting = context.ReadValueAsButton();
    public void OnCrouch(InputAction.CallbackContext context) => _isCrouching = context.ReadValueAsButton();
}