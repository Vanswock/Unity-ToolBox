using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject spawnPrefab;
    private Vector3 spawnPos = new Vector3(25, 0, 0);
    private float spawnDelay = 2;
    private float spawnRepeat = 1.5f;
    private PlayerController playerControllerScript;
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        InvokeRepeating("SpawnObstacle", spawnDelay, spawnRepeat);  
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void SpawnObstacle()
    {   if (playerControllerScript.gameOver == false)
        {
            Instantiate(spawnPrefab, spawnPos, spawnPrefab.transform.rotation);
        }
    }
}
