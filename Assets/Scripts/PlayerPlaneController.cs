using UnityEngine;

public class PlayerPlaneController : MonoBehaviour
{
    public Rigidbody playerRb;
    int force = 5;
    int speed = 5;
    int speedtogoUp = 200;
    float gravityModifier = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics.gravity *= gravityModifier;
        playerRb =GetComponent<Rigidbody>();
       
    }

    // Update is called once per frame
    void Update()
    {
       transform.Translate(Vector3.forward*Time.deltaTime*speed);
        
       if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(Vector3.down);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(Vector3.up);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            playerRb.AddForce(Vector3.up * speedtogoUp);
        }
    }
}
