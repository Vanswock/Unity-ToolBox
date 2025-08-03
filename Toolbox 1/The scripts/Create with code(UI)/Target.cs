using UnityEngine;

public class Target : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameManager gameManager;
    private Rigidbody targetRb;
    private int minForce = 14;
    private int maxForce = 18;
    private int randomToruqe = 10;
    private int xRange = 4;
    private int ySpawnpos = -2;

    public ParticleSystem particleEffect;
    public int scoreValue;

    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        targetRb = GetComponent<Rigidbody>();
        targetRb.AddForce(RandomForce(), ForceMode.Impulse);
        targetRb.AddTorque(TroquePos(), TroquePos(), TroquePos(), ForceMode.Impulse);
        transform.position = SpawnPos();

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnMouseDown()
    {
        if (gameManager.isgameActive)
        {
            Destroy(gameObject);
            Instantiate(particleEffect, transform.position, particleEffect.transform.rotation);
            gameManager.UpdateText(scoreValue);
        }
        
    }
    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        if (!gameObject.CompareTag("Bad"))
        { 
         gameManager.GameOver();
        }
    }
    Vector3 RandomForce()
    
    {
        return Vector3.up * Random.Range(minForce, maxForce);
    }
    float TroquePos()
    {
        return Random.Range(-randomToruqe, randomToruqe);
    }

    Vector3 SpawnPos()
    {
        return new Vector3(Random.Range(-xRange, xRange), ySpawnpos); 
    }
    
}
