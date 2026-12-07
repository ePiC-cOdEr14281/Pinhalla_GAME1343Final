using UnityEngine;
using TMPro;
using System.Security.Cryptography.X509Certificates;



public class GameManager : MonoBehaviour
{
    private GameManager instance;
    public TextMeshProUGUI roundScoreText;
    public TextMeshProUGUI totalScoreText;
    public TextMeshProUGUI ballDisplayText;
    public GameObject launcher;
    public GameObject ballCheckBox;
    private LauncherScript launcherScript;
    private BallCheckBoxScript ballCheckScript;

    public GameObject[] bumpers;
    public GameObject ballSpawner;

    public GameObject[] portalObjects;
    private PinballSpawnLauncher ballSpawnerScript;

    
    private int roundScore = 0;
    private int[] roundScores;
    private int totalScore = 0;

    public int lives = 2;

    private void Awake()
    {
        instance = this; //lazy singleton
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(GameObject bumper in bumpers) //Sets each bumper's Game Manger Reference to this Game Manager (For Scoring Purposes)
        {
            BumperScript bumperScript = bumper.GetComponent<BumperScript>();
            if (bumperScript)
            {
                bumperScript.gameManagerRef = this;
            }
        }

        foreach(GameObject portal in portalObjects)
        {
            PortalScript ps = portal.GetComponent<PortalScript>();
            if (ps)
            {
                ps.gameManagerRef = this;
            }
        }

        ballSpawnerScript = ballSpawner.GetComponent<PinballSpawnLauncher>();
        launcherScript = launcher.GetComponent<LauncherScript>();
        ballCheckScript = ballCheckBox.GetComponent<BallCheckBoxScript>();
        roundScores = new int[lives];

        //Set Score Displays to 0
        totalScoreText.text = totalScore.ToString();
        roundScoreText.text = roundScore.ToString();
        ballDisplayText.text = lives.ToString();

        StartRound();
    }

    //Update goes here if needed

    public void StartRound()
    {
        Debug.Log("Round Start!");
        roundScore = 0;
        roundScoreText.text = roundScore.ToString();
        ballDisplayText.text = (3 - lives).ToString();
        launcherScript.SetLaunch(true);
        launcherScript.pinballDecoy.SetActive(true);
        Debug.Log("Hold Spacebar to Wind Up the Launcher!");
    }

    public void RoundEnd()
    {
        Debug.Log("Round End!");
        Debug.Log("Ball: " + (3 - lives) + " || Round Score: " + roundScore);
        UpdateTotalScore(roundScore);
        ballCheckScript.numOfChecks++;
        if (lives <= 0)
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
        //roundScores[4 - lives] = roundScore;
        roundScoreText.text = roundScore.ToString();
    }

    public void UpdateTotalScore(int score)
    {
        totalScore += score;
        totalScoreText.text = totalScore.ToString();
    }

    public void GameOver()
    {
        Debug.Log("Game Over");
        Debug.Log("Total Score: " + totalScore);
    }
}
