using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnManagerMissle : MonoBehaviour
{
    public GameObject[] objectPrefabs;
    public GameObject bus;
    private float spawnDelay = 2;
    private float spawnInterval = 3f;
    public ParticleSystem explosionParticle;

    // private PlayerControllerX playerControllerScript;
    private BusHealth bushealthScript;
    private VictroyScoreTransition victroyScript;

    // Start is called before the first frame update
    void Start()
    {

        //   playerControllerScript = GameObject.Find("Player").GetComponent<PlayerControllerX>();
            bushealthScript=GameObject.Find("Bus").GetComponent<BusHealth>();
           victroyScript=GameObject.Find("Bus").GetComponent<VictroyScoreTransition>();
       
        SpawnAtInterval();
    }
    private void SpawnAtInterval()
    {
       
         InvokeRepeating("SpawnObjects", spawnDelay, spawnInterval); 
    }
   

    // Spawn obstacles
    void SpawnObjects()
    {
        if (bushealthScript.busHealth <= 0||victroyScript.score>=victroyScript.scoretowin)
        {
            return; // Do nothing if bus is dead
        }
        // Set random spawn location and random object index
        float minrange = 1.5f;
        float maxrange = 8;
        float zspawnLocation = 9;
        float xspawnLocation = -1.116f;

        Vector3 spawnLocation = new Vector3(xspawnLocation, Random.Range(minrange, maxrange), zspawnLocation);
        int index = Random.Range(0, objectPrefabs.Length);

        // If game is still active, spawn new object
      //  if (playerControllerScript.gameOver == false)
       // {
          GameObject enemy=  Instantiate(objectPrefabs[index], spawnLocation, objectPrefabs[index].transform.rotation);
        enemy.GetComponent<EnemyMoveAtBus>().bus = bus;
        enemy.GetComponent<EnemyMoveAtBus>().explosionParticle = explosionParticle;
        // }

    }
}
