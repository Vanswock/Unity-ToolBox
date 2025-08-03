using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Button button;
    private GameManager gameManager;    
    public int difficulty;
    void Start()
    {
        button= GetComponent<Button>();
        gameManager=GameObject.Find("Game Manager").GetComponent<GameManager>();
        button.onClick.AddListener(OnDifficulty);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnDifficulty()
    {
        gameManager.StarGame(difficulty);
    }
}
