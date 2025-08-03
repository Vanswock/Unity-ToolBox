using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BusHealth : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI bushealthText;
    public int busHealth = 90;
    public bool isGameactive;
    public TextMeshProUGUI gameoverText;
    public Button restartButton;
    void Start()
    {
        gameoverText.gameObject.SetActive(false);
        isGameactive = true;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void UpdateText(int healthTodec = 30)
    {
        busHealth -= healthTodec;
        bushealthText.text = "Bus Health: " + busHealth;
        GameOverText();
    }
    private void OnCollisionEnter(Collision other)
    {
        // If enemy collides with either goal, destroy it
        if (other.gameObject.tag == "Enemy")
        {
         UpdateText();
        }

    }
    public void GameOverText() 
    {
        if (busHealth <= 0) 
        {
            restartButton.gameObject.SetActive(true);
            gameoverText.gameObject.SetActive(true);
            isGameactive=true;
  
        }
    }
    public void RestartGame()
    { 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
