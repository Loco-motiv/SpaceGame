using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private GameObject beaconPrefab;
    [SerializeField] private GameObject asteroidPrefab;
    [SerializeField] private GameObject finishZonePrefab;

    [SerializeField] private int beaconCount = 10;
    [SerializeField] private float distanceBetweenBeacons = 300f;
    [SerializeField] private float pathJitter = 100f;

    [SerializeField] private int asteroidsPerSegment = 50;
    [SerializeField] private float asteroidSpawnRadius = 150f;
    [SerializeField] private float safeZoneRadius = 30f;
    [SerializeField] private Vector2 asteroidScaleMinMax = new Vector2(5f, 25f);

    private void Start()
    {
        GenerateLevel();
    }

    private void GenerateLevel()
    {
        Vector3 currentPos = Vector3.zero;
        Vector3 previousPos = currentPos;

        for (int i = 0; i < beaconCount; i++)
        {
            currentPos += new Vector3(
                Random.Range(-pathJitter, pathJitter),
                Random.Range(-pathJitter, pathJitter),
                distanceBetweenBeacons
            );

            Instantiate(beaconPrefab, currentPos, Quaternion.identity, transform);
            SpawnAsteroidsInSegment(previousPos, currentPos);
            
            previousPos = currentPos;
        }

        GameObject spawnedFinish = null;
        if (finishZonePrefab != null)
        {
            spawnedFinish = Instantiate(finishZonePrefab, currentPos + Vector3.forward * distanceBetweenBeacons, Quaternion.identity, transform);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.InitializeLevel(spawnedFinish);
        }
    }

    private void SpawnAsteroidsInSegment(Vector3 start, Vector3 end)
    {
        for (int i = 0; i < asteroidsPerSegment; i++)
        {
            float t = Random.Range(0f, 1f);
            Vector3 pointOnLine = Vector3.Lerp(start, end, t);
            
            Vector3 randomOffset = Random.insideUnitSphere * asteroidSpawnRadius;

            if (randomOffset.magnitude < safeZoneRadius)
            {
                randomOffset = randomOffset.normalized * safeZoneRadius;
            }

            Vector3 spawnPos = pointOnLine + randomOffset;
            GameObject asteroid = Instantiate(asteroidPrefab, spawnPos, Random.rotation, transform);
            
            float scale = Random.Range(asteroidScaleMinMax.x, asteroidScaleMinMax.y);
            asteroid.transform.localScale = Vector3.one * scale;
        }
    }
}