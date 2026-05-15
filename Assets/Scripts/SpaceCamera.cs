using UnityEngine;

public class SpaceCamera : MonoBehaviour
{
    [Header("Targeting")]
    [SerializeField] private Transform target;
    
    [Header("Distance")]
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -15);
    [SerializeField] private float smoothSpeed = 10f;
    [SerializeField] private float rotationSmoothSpeed = 5f;

    [Header("Dynamic Effects")]
    [SerializeField] private float fovMultiplier = 0.1f;
    [SerializeField] private float minFov = 60f;
    [SerializeField] private float maxFov = 90f;

    private Camera cam;
    private Rigidbody targetRb;

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (target != null)
            targetRb = target.GetComponent<Rigidbody>();
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);

        transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, Time.deltaTime * rotationSmoothSpeed);

        if (targetRb != null)
        {
            float speed = targetRb.linearVelocity.magnitude;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, minFov + (speed * fovMultiplier), Time.deltaTime * 2f);
            cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, minFov, maxFov);
        }
    }
}