using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public Rigidbody playerRb;
    public GameObject focalPoint;
    public GameObject powerupIndicator;
    public float speed = 5;
    private float powerUpStrength = 10;
    public bool powerUp= false;
    void Start()
    {
        playerRb=GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("FocalPoint");
    }

    // Update is called once per frame
    void Update()
    {
        float forwardInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focalPoint.transform.forward * forwardInput * speed*Time.deltaTime);
        powerupIndicator.transform.position = transform.position+ new Vector3(0.7f, 1.7f, -0.4f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PowerUp"))
        {
            powerUp = true;
            Destroy(other.gameObject);
            powerupIndicator.SetActive(true);
            StartCoroutine(PowerupCountdownRoutine());
           
        }

    }
    IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(2);
        powerUp = false;
        powerupIndicator.SetActive(false);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy")&& powerUp)

        {
            Rigidbody enemyRigidbody=collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayfromplayer = collision.gameObject.transform.position - transform.position;
            enemyRigidbody.AddForce(awayfromplayer * powerUpStrength, ForceMode.Impulse);
            Debug.Log("Object has cloided with:"+ collision.gameObject.name+"and power up is set to " +powerUp);
        }
    }
}
