using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.UI;
using UnityEngine.UI;

public class PlayerControllerRotation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject gun;
    public GameObject person;
    public GameObject projectilePrefab;
    public TextMeshProUGUI busHealthtext;
    public TextMeshProUGUI Victory;
    public TextMeshProUGUI scoreText;
    private BusHealth bushealthScript;
    private VictroyScoreTransition victoryScript;
    
    public float rotationSpeed = 1f;
    public float minXgun = -30f; // Up limit for gun
    public float maxXgun = 25f;  // Down limit for gun
    public float minXperson = -4f; // Up limit for person
    public float maxXperson = 5f;  // Up limit for person
    private float currentXgun = 0f;
    private int score=0;
    //private float currentXperson = 0f;
    private int bushealth=90;

    void Start()
    {
        bushealthScript=GameObject.Find("Bus").GetComponent<BusHealth>();
        victoryScript=GameObject.Find("Bus").GetComponent<VictroyScoreTransition>();
    }

    // Update is called once per frame
    void Update()
    {

        // Press W = rotate up
        if (Input.GetKey(KeyCode.W))
        {
            if (!bushealthScript.gameoverText.IsActive()|| victoryScript.score>=victoryScript.scoretowin)
            {
                currentXgun -= rotationSpeed;
              //  currentXperson -= rotationSpeed;
            }
        }

        // Press S = rotate down
        if (Input.GetKey(KeyCode.S))
        {
            if (!bushealthScript.gameoverText.IsActive()|| victoryScript.score >= victoryScript.scoretowin)
            {
                currentXgun += rotationSpeed;
                //  currentXperson += rotationSpeed;
            }
        }

        // Clamp X rotation
        currentXgun = Mathf.Clamp(currentXgun, minXgun, maxXgun);
        // currentXperson = Mathf.Clamp(currentXgun, minXperson, maxXperson);

        // Apply rotation to gun and person
        gun.transform.localRotation = Quaternion.Euler(currentXgun, 0, 0);
        //  person.transform.localRotation = Quaternion.Euler(currentXperson, 0, 0);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!bushealthScript.gameoverText.IsActive()|| victoryScript.score >= victoryScript.scoretowin)
            {
                Instantiate(projectilePrefab, gun.transform.position, gun.transform.rotation);
            }
            

        }
    }
    public void UpdateText(int healthTodec=30)
    {
        bushealth -= healthTodec;
        busHealthtext.text = "Bus Health: " + bushealth;
    }



}
