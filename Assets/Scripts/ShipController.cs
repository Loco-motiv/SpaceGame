using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class ShipController : MonoBehaviour
{
    [Header("Linear Thrust")]
    [SerializeField] private float thrustForward = 1000f;
    [SerializeField] private float thrustSideways = 1000f;
    [SerializeField] private float thrustVertical = 1000f;

    [Header("Rotational Torque")]
    [SerializeField] private float torquePitch = 500f;
    [SerializeField] private float torqueYaw = 500f;
    [SerializeField] private float torqueRoll = 500f;

    [Header("Brake Ability")]
    [SerializeField] private float brakeCooldown = 5f;
    [SerializeField] private float brakeMultiplier = 0.1f;

    [Header("Mouse Control")]
    [SerializeField] private float mouseSensitivity = 0.1f;

    private Rigidbody rb;
    private Vector3 linearInput;
    private Vector3 rotationalInput;
    
    private float mouseSpikeTimer = 0.5f;
    private float lastBrakeTime = -100f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        HandleInputs();
    }

    private void HandleInputs()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        if (keyboard == null || mouse == null) return;

        if (keyboard.leftShiftKey.wasPressedThisFrame)
        {
            TryUseBrake();
        }

        float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
        float y = (keyboard.spaceKey.isPressed ? 1f : 0f) - (keyboard.cKey.isPressed ? 1f : 0f);
        float z = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
        linearInput = new Vector3(x, y, z);

        Vector2 mouseDelta = mouse.delta.ReadValue() * mouseSensitivity;
        
        if (mouseSpikeTimer > 0)
        {
            mouseSpikeTimer -= Time.deltaTime;
            mouseDelta = Vector2.zero; 
        }

        float roll = (keyboard.qKey.isPressed ? 1f : 0f) - (keyboard.eKey.isPressed ? 1f : 0f);
        
        rotationalInput = new Vector3(-mouseDelta.y, mouseDelta.x, roll);
    }

    private void TryUseBrake()
    {
        if (Time.time - lastBrakeTime >= brakeCooldown)
        {
            rb.linearVelocity *= brakeMultiplier;
            rb.angularVelocity *= brakeMultiplier;
            
            lastBrakeTime = Time.time;
        }
    }

    public float GetBrakeCooldownRemaining()
    {
        float remaining = brakeCooldown - (Time.time - lastBrakeTime);
        return Mathf.Max(0, remaining);
    }

    private void FixedUpdate()
    {
        ApplyPhysics();
    }

    private void ApplyPhysics()
    {
        Vector3 force = new Vector3(
            linearInput.x * thrustSideways,
            linearInput.y * thrustVertical,
            linearInput.z * thrustForward
        );
        rb.AddRelativeForce(force, ForceMode.Force);

        Vector3 torque = new Vector3(
            rotationalInput.x * torquePitch,
            rotationalInput.y * torqueYaw,
            rotationalInput.z * torqueRoll
        );
        rb.AddRelativeTorque(torque, ForceMode.Force);
    }
}