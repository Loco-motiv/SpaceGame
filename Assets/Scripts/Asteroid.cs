using UnityEngine;
using System.Threading.Tasks;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Asteroid : MonoBehaviour
{
    [SerializeField] private float pushForceMultiplier = 50f;
    [SerializeField] private float minPushForce = 500f;
    [SerializeField] private float maxPushForce = 2000f;
    [SerializeField] private int stunDurationMs = 500;

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out Rigidbody playerRb))
        {
            float impactSpeed = collision.relativeVelocity.magnitude;
            float force = Mathf.Clamp(impactSpeed * pushForceMultiplier, minPushForce, maxPushForce);

            playerRb.AddForceAtPosition(collision.contacts[0].normal * force, collision.contacts[0].point, ForceMode.Impulse);
        }

        if (collision.gameObject.TryGetComponent(out ShipController shipController))
        {
            _ = ApplyStunAsync(shipController);
        }
    }

    private async Task ApplyStunAsync(ShipController controller)
    {
        if (controller == null) return;
        
        controller.enabled = false;
        await Task.Delay(stunDurationMs);
        
        if (controller != null)
        {
            controller.enabled = true;
        }
    }
}