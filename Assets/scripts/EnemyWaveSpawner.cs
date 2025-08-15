using UnityEngine;

public class EnemyWaveSpawner : MonoBehaviour
{
    [Header("Configurações")]
    public GameObject enemyPrefab;
    public int enemiesPerWave = 5;
    public float timeBetweenWaves = 10f;
    public Transform[] spawnPoints;

    private int waveCount = 0;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= timeBetweenWaves)
        {
            SpawnWave();
            timer = 0f;
        }
    }

    void SpawnWave()
    {
        waveCount++;
        Debug.Log("Spawnando onda: " + waveCount);

        for (int i = 0; i < enemiesPerWave; i++)
        {
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
}