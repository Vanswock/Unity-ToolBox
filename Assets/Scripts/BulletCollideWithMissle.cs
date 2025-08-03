using UnityEngine;
using TMPro;
public class BulletCollideWithMissle : MonoBehaviour

{
    public VictroyScoreTransition scoreScript;
    public GameObject explosionPrefab; // Drag explosion prefab in Inspector
    public float explosionLifetime = 2f; // Seconds before explosion is destroyed
    public int score=0;

    private void Start()
    {
        scoreScript = GameObject.Find("Bus").GetComponent<VictroyScoreTransition>();

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Spawn explosion at collision point
            GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);

            // Destroy explosion after set time
            Destroy(explosion, explosionLifetime);

            // Destroy both bullet and missile
            Destroy(other.gameObject); // Missile
            Destroy(gameObject);       // Bullet
          scoreScript.UpdateText();
        }
    }
   
}

