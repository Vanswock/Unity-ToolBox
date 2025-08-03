using Unity.VisualScripting;
using UnityEngine;

public class Cam2 : MonoBehaviour
    
{  public Camera cam2;
    public GameObject Player;
    private Vector3 offset= new Vector3(-6.62f, 8.5f,24.09f);
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
   
    void FixedUpdate()
    {
       

        if (Player.transform.position.z>60) {
            cam2.enabled = true ;
        }
        if (Player.transform.position.z<60) {
            cam2.enabled = false;
        }

        
        transform.position = Player.transform.position + offset;
    }
}
