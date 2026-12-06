using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;


public class GameManager : MonoBehaviour
{
    public int lives = 3;

    public GameObject[] bumpers;
    private int roundScore = 0;
    private int[] roundScores;
    private int totalScore = 0;
    
    
    //public GameObject pinballPrefab;
    public GameObject ballSpawner;
    private PinballSpawnLauncher ballSpawnerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballSpawnerScript = ballSpawner.GetComponent<PinballSpawnLauncher>();
        roundScores = new int[lives];
        StartRound();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartRound()
    {
        Debug.Log("Round Start!");
        roundScore = 0;
        ballSpawnerScript.SpawnBall();
    }

    public void RoundEnd()
    {
        Debug.Log("Round End!");
        Debug.Log("Ball: " + (4 - lives) + " || Round Score: " + roundScore);
        UpdateTotalScore(roundScore);
        if (lives < 1)
        {
            GameOver();
        }
        else
        {
            
            lives--;
            Debug.Log("Lives Remaining: " + lives);
            Debug.Log("Next Round!");
            StartRound();
        }
    }

    public void UpdateRoundScore(int score)
    {
        roundScore += score;
    }

    public void UpdateTotalScore(int score)
    {
        totalScore += score;
    }

    public void GameOver()
    {
        Debug.Log("Game Over");
        Debug.Log("Total Score: " + totalScore);
    }
}
