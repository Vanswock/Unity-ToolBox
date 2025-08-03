using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float horizontalInput;
    public float speed;
    public float xRange = 10f;
    public float verticalInput;
    public float zRangeFront = 15f;
    public float zRangeBack = -3f;
    public GameObject projectilePrefab;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x<-xRange) {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }

        if ( transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.z > zRangeFront)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeFront);
        }
        if (transform.position.z < zRangeBack)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeBack);
        }
        float horizontalInput = Input.GetAxis("Horizontal"); 
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(horizontalInput, 0,verticalInput);
        movement = movement.normalized * speed;
        transform.Translate(movement * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space)) { 
        Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
            
        }
    }
}
