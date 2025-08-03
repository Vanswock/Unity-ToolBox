using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.UI;
using UnityEngine.UI;
public class EnemyMoveAtBus : MonoBehaviour
{
    public float speed = 10;
    private Rigidbody enemyRb;
   [HideInInspector] public GameObject bus; //enemy object doesnt exist in hirearchy and is a prefab. So you cant assign gameobjects to it. So instead we refrence this in spawnmanager so when the prefab clone spawns it gets assinged this gameobject.
    [HideInInspector] public ParticleSystem explosionParticle; // enemy object doesnt exist in hirearchy and is a prefab. So you cant assign gameobjects to it. So instead we refrence this in spawnmanager so when the prefab clone spawns it gets assinged this gameobject.
   
   

    // Start is called before the first frame update
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        explosionParticle.Stop();

    }

    // Update is called once per frame
    void Update()
    {

        // Set enemy direction towards player goal and move there
        if (bus != null)
        {
            Vector3 lookDirection = (bus.transform.position - transform.position).normalized;
            enemyRb.AddForce(lookDirection * speed * Time.deltaTime);
        }
    }
    

    private void OnCollisionEnter(Collision other)
    {
        // If enemy collides with either goal, destroy it
        if (other.gameObject.name == "Bus")
        {
           
            Destroy(gameObject);
            explosionParticle.Play();
        }
        else if (other.gameObject.name == "Van")
        {
            Destroy(gameObject);
            explosionParticle.Play();
        } 

    }


}
