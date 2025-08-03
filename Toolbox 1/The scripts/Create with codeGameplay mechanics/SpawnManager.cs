using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject enemyPrefab;
    public GameObject powerupPrefab;
    private float spawnRange = 9;
    public int enemyCount;
    private int waveCount = 1;
    void Start()
    {
        SpawnEnemies(waveCount);
        Instantiate(powerupPrefab, SpawnRandomEnemy(), powerupPrefab.transform.rotation);
    }

    // Update is called once per frame 
    void Update()
    {
        enemyCount = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
        if (enemyCount == 0)
        {
            waveCount++;
            SpawnEnemies(waveCount);
            Instantiate(powerupPrefab, SpawnRandomEnemy(), powerupPrefab.transform.rotation);
        }
    }
    void SpawnEnemies(int enemiestoSpawn)
    {
        for (int i = 0; i < enemiestoSpawn; i++)
        {
            Instantiate(enemyPrefab, SpawnRandomEnemy(), enemyPrefab.transform.rotation);
        }
    }
    private Vector3 SpawnRandomEnemy()
    {
        float spawnPosX = Random.Range(-spawnRange, spawnRange);
        float spawnPosZ = Random.Range(-spawnRange, spawnRange);
        Vector3 randomPos = new Vector3(spawnPosX, 0, spawnPosZ);
        return randomPos;
    }
}
