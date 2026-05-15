using UnityEngine;

public class BeaconVisuals : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float pulseAmount = 0.3f;

    private Vector3 startScale;
    private Light beaconLight;
    private float startLightIntensity;

    private void Start()
    {
        startScale = transform.localScale;

        beaconLight = GetComponentInChildren<Light>();
        if (beaconLight != null)
        {
            startLightIntensity = beaconLight.intensity;
        }
    }

    private void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.right * (rotationSpeed * 0.5f) * Time.deltaTime, Space.World);


        float pulse = Mathf.Abs(Mathf.Sin(Time.time * pulseSpeed)) * pulseAmount;
        transform.localScale = startScale + (Vector3.one * pulse);

        if (beaconLight != null)
        {
            beaconLight.intensity = startLightIntensity + (pulse * startLightIntensity * 2f);
        }
    }
}