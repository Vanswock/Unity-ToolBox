using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.UI;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<GameObject> target;
    private int spawnTime = 2;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOvertext;
    public Button restartButton;
    private int score;
    public bool isgameActive;
    public GameObject title;

    void Start()
    {
       
             
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator SpawnRandom()
    {
        while (isgameActive)
        {
            yield return new WaitForSeconds(spawnTime);
            int index = Random.Range(0, target.Count);
            Instantiate(target[index]);
        }
    }
    public void UpdateText(int scoretoAdd)
    {
        score += scoretoAdd;
        scoreText.text = "Score:" + score;
    }
    public void GameOver()
    {  
       gameOvertext.gameObject.SetActive(true);
       isgameActive=false;
       restartButton.gameObject.SetActive(true);
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void StarGame(int difficulty)
    {
        isgameActive = true;
        spawnTime/=difficulty;
        score = 0;
        StartCoroutine(SpawnRandom());
        UpdateText(0);
        title.SetActive(false);
    }
}
