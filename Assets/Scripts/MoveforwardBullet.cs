using UnityEngine;

public class MoveforwardBullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 40;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    { 
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        float outofBound = 30f;
        if (transform.position.z >= outofBound) { 
         Destroy(gameObject);
        }
    }
}

