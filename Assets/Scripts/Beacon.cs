using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class Beacon : MonoBehaviour
{
    [SerializeField] private float impulseForce = 1500f;
    [SerializeField] private float velocityRetention = 0.1f;
    [SerializeField] private UnityEvent onBeaconCollected;

    public event Action OnCollected;

    private void Start()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (other.TryGetComponent(out Rigidbody playerRb))
        {
            playerRb.linearVelocity *= velocityRetention;
            playerRb.angularVelocity *= velocityRetention;

            playerRb.AddForce(other.transform.forward * impulseForce, ForceMode.Impulse);
        }

        onBeaconCollected?.Invoke();
        OnCollected?.Invoke();
        gameObject.SetActive(false);
    }
}