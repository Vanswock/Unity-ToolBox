using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called before the first frame update 

    [SerializeField]private float speed = 7f;
    [SerializeField]private float rotspeed = 10f;

    private bool isWalking;
    private void Update() {
        /* Vector3 InputKeys = new Vector3(0, 0, 0);


            if (Input.GetKey(KeyCode.Space)) { InputKeys.z = +1; }
             if (Input.GetKey(KeyCode.LeftShift)) { InputKeys.z = -1; }

             if (Input.GetKey(KeyCode.RightShift)) { InputKeys.z = -1; }

          Vector3 settingto1d = new Vector3(0f, InputKeys.z, 0f);
          transform.position += settingto1d * speed * Time.deltaTime; */


         Vector2 InputKeys = new Vector2(0, 0);

        if (Input.GetKey(KeyCode.W)) { InputKeys.y = +1; }
        if (Input.GetKey(KeyCode.A)) { InputKeys.x = -1; }
        
        if (Input.GetKey(KeyCode.S)) { InputKeys.y = -1; }
        if (Input.GetKey(KeyCode.D)) { InputKeys.x = 1;  }
    
        InputKeys = InputKeys.normalized;
        Vector3 settingto2d= new Vector3(InputKeys.x,0f, InputKeys.y) ;
        transform.position += settingto2d*speed*Time.deltaTime;

        isWalking = settingto2d != Vector3.zero; 
        transform.forward = Vector3.Slerp(transform.forward, settingto2d, Time.deltaTime*rotspeed);
        
        Debug.Log(InputKeys);
        


    }

    public bool IsWalking() { 
        return isWalking;
    }
}
