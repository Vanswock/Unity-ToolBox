using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField]private int speed;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    private int count;
    private float movementx;
    private float movementy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
    }
    

    void OnMove(InputValue movementValue) {
        //setting up movement directions
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementx = movementVector.x;
        movementy = movementVector.y;
    }
    void SetCountText() {//collecting the pickupfrefabs, we we are setting the text
        countText.text = "count:" + count.ToString();
        if (count >= 8) {
            winTextObject.SetActive(true);
            winTextObject.tag = "You Win!";
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }
    private void FixedUpdate()
    {//Character movement
        Vector3 movement= new Vector3 (movementx, 0.0f, movementy);
        rb.AddForce(movement*speed);
    }
    private void OnCollisionEnter(Collision collision)
    { //what happens when you collide with enemy
        if (collision.gameObject.CompareTag("Enemy")) 
        {
            Destroy(gameObject);
            winTextObject.SetActive(true);
            winTextObject.tag = "You Lose";
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText ();
        }
    }
}
