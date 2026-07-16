using UnityEngine;
using Photon.Pun;
using System.Collections;

/// <summary>
/// Controler FPS simplificado para móvil usando CharacterController.
/// - Usa VirtualJoystick para movimiento y toque para rotar la cámara.
/// - Maneja correr/agacharse/saltar y llamada a WeaponManager.Fire()
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class TouchFPSController : MonoBehaviourPun
{
    public float walkSpeed = 3.5f;
    public float runSpeed = 6.5f;
    public float jumpSpeed = 5f;
    public float gravity = 9.81f;
    public Transform cameraHolder;
    public VirtualJoystick moveJoystick;
    public float lookSensitivity = 0.2f;
    public RectTransform lookArea; // area to drag for looking
    private CharacterController controller;
    private Vector3 velocity;
    private float pitch = 0f;
    private float yaw = 0f;
    private bool isRunning = false;
    private bool isCrouched = false;

    private WeaponManager weaponManager;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        weaponManager = GetComponent<WeaponManager>();
        if (!photonView.IsMine)
        {
            enabled = false;
            return;
        }

        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        if (!photonView.IsMine) return;

        HandleMovement();
        HandleLook();
        HandleActions();
    }

    void HandleMovement()
    {
        Vector2 dir = moveJoystick != null ? moveJoystick.Direction() : Vector2.zero;
        float speed = isRunning ? runSpeed : walkSpeed;
        Vector3 move = transform.right * dir.x + transform.forward * dir.y;
        controller.Move(move * speed * Time.deltaTime);

        // gravity/jump
        if (controller.isGrounded)
        {
            if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space)) velocity.y = jumpSpeed;
        }
        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleLook()
    {
        // Simple touch look: track touch delta on right side of screen
        if (Input.touchCount > 0)
        {
            foreach (var t in Input.touches)
            {
                if (t.phase == TouchPhase.Moved && t.position.x > Screen.width * 0.5f)
                {
                    yaw += t.deltaPosition.x * lookSensitivity;
                    pitch -= t.deltaPosition.y * lookSensitivity;
                    pitch = Mathf.Clamp(pitch, -85, 85);
                    cameraHolder.localEulerAngles = new Vector3(pitch, 0, 0);
                    transform.eulerAngles = new Vector3(0, yaw, 0);
                }
            }
        }
        else
        {
            // Optional: mouse fallback
            yaw += Input.GetAxis("Mouse X") * lookSensitivity * 10f;
            pitch -= Input.GetAxis("Mouse Y") * lookSensitivity * 10f;
            pitch = Mathf.Clamp(pitch, -85, 85);
            cameraHolder.localEulerAngles = new Vector3(pitch, 0, 0);
            transform.eulerAngles = new Vector3(0, yaw, 0);
        }
    }

    void HandleActions()
    {
        // Fire
        if (Input.touchCount > 0)
        {
            // Example: second finger tap to fire (you'll want real UI button)
            foreach (var t in Input.touches)
            {
                if (t.phase == TouchPhase.Began && t.position.x < Screen.width * 0.5f)
                {
                    weaponManager?.PrimaryFire();
                }
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0)) weaponManager?.PrimaryFire();
        }

        // Sprint (example: two-finger hold)
        isRunning = Input.GetKey(KeyCode.LeftShift);
        // Crouch/jump via UI buttons should call methods that set isCrouched or trigger Jump
    }
}
