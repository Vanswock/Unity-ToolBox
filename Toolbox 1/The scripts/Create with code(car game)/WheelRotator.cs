using Unity.VisualScripting;
using UnityEngine;

public class WheelRotator : MonoBehaviour
{
    private float speed=200;
    private float rotate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rotate = Input.GetAxis("Vertical");
        

            transform.Rotate(Vector3.right * Time.deltaTime * speed*rotate );
        
    }
}
