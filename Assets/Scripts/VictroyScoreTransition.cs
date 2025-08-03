using UnityEngine;
using TMPro;

public class VictroyScoreTransition : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI victory;
    public TextMeshProUGUI scoreText;
    public int score;
    public int scoretowin=10;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        
    }
   
    public void UpdateText(int scoretoAdd = 1)
    {
        score += scoretoAdd;
        scoreText.text = "Score:" + score;
        if (score >= scoretowin) {
            victory.gameObject.SetActive(true);
        }
    }
}
