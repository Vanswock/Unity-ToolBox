using UnityEngine;

public class PlayerController : MonoBehaviour
{  private float speed=15f;
   private float turnSpeed=20f;
   private float horizontalDist;
   private float verticalDist;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

      
    }

    // Update is called once per frame
    void Update()
    { 
        horizontalDist = Input.GetAxis("Horizontal");
        verticalDist = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * Time.deltaTime * speed*verticalDist);
        transform.Rotate(Vector3.up*Time.deltaTime*turnSpeed*horizontalDist*verticalDist);
        
    }
}
