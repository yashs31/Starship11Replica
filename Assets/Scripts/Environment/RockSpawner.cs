using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    [Header("Pool & Prefab")]
    [SerializeField] private GameObject rockPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Timing")]
    [SerializeField] private float minSpawnInterval = 0.8f;
    [SerializeField] private float maxSpawnInterval = 2.0f;
    [SerializeField] private bool spawnOnStart = true;

    [Header("Optional Random Rotation")]
    [SerializeField] private bool randomRotation = true;

    private float nextSpawnTimer;
    private bool isSpawning;

    private void Start()
    {
        isSpawning = spawnOnStart;
        ScheduleNextSpawn();
    }

    private void Update()
    {
        if (!isSpawning || rockPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
            return;

        nextSpawnTimer -= Time.deltaTime;
        if (nextSpawnTimer <= 0f)
        {
            SpawnRock();
            ScheduleNextSpawn();
        }
    }

    public void StartSpawning() => isSpawning = true;
    public void StopSpawning() => isSpawning = false;

    private void ScheduleNextSpawn()
    {
        nextSpawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void SpawnRock()
    {
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        if (spawnPoint == null)
            return;

        Quaternion spawnRot = randomRotation ? Random.rotation : spawnPoint.rotation;
        ObjectPooler.Instance.Get(rockPrefab, spawnPoint.position, spawnRot);
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnPoints == null)
            return;

        Gizmos.color = Color.green;
        foreach (Transform point in spawnPoints)
        {
            if (point != null)
                Gizmos.DrawWireSphere(point.position, 0.5f);
        }
    }
}
