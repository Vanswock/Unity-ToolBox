using UnityEngine;

public class Moveleft : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is create
    [SerializeField] private float speed = 30;
   // private PlayerController playerControllerScript;
    private float destoryOutOfBound = -2;
    void Start()
    {
       // playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
       // if (playerControllerScript.gameOver == false)
       // {
            transform.Translate(Vector3.back * Time.deltaTime * speed);
       // }
       // if (transform.position.x < destoryOutOfBound && gameObject.CompareTag("Obstacle"))
       // {
        //    Destroy(gameObject);
       // }
    }
}
