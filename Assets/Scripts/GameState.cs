using TMPro;

using UnityEngine;


public class GameState : MonoBehaviour
{
    public static GameState Instance; // SIngleton accessed anywhere


    public int score;
    public float timeRemaining = 60f; // 3 minutes in seconds
    public bool isGameOver = false;

    public TMP_Text scoreText;
    public TMP_Text timerText;

    public GameObject endScreen;
    public GameObject winScreen;
    public TMP_Text finalScoreText;
    public TMP_Text winFinalScoreText;
    public AudioSource audioSource;
    public AudioClip scoreSound;    
    public AudioClip deductionSound;  
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Set the initial UI text when the game starts
        scoreText.SetText("Score: " + score.ToString());
    }

    void Update()
    {
        
        if (isGameOver) return;

        // Count down the timer
        timeRemaining -= Time.deltaTime;

        //Stop the timer from going below zero
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            EndGame();
     
        }


        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        
        timerText.SetText($"Time: {minutes:00}:{seconds:00}");
    }

    
    public void AddScore(int amount)
    {
        score += amount;
        scoreText.SetText("Score: " + score.ToString());
        audioSource.PlayOneShot(scoreSound);
        if (score >= 50) { WinGame(); };
    }

    public void RemoveScore(int amount)
    {
        score -= amount;
        scoreText.SetText("Score: " + score.ToString());
        audioSource.PlayOneShot(deductionSound);
    }

    void WinGame()
    {
        isGameOver = true;
        Time.timeScale = 0f; //freezesa game
        endScreen.SetActive(true);
        winFinalScoreText.SetText("Score: " + score.ToString());
    }
    void EndGame()
    {
        isGameOver = true;
        Time.timeScale = 0f; //freezesa game

        if (endScreen != null)
        {
            endScreen.SetActive(true);
            finalScoreText.SetText("Score: " + score.ToString());
        }
    }
}