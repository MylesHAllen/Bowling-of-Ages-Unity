using JetBrains.Annotations;
using System.Xml.Schema;
using TMPro;
//using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
//using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;
// Lets unity access the scene management tool
using UnityEngine.SceneManagement;



public class ScriptGameManager : MonoBehaviour
{
    public TMP_Text ScoreNumberText;
    public TMP_Text LevelNumberText;
    public int TotalScore;

    // Variables for ball teleporting
    private int Counter = 1;
    private int level;
    private Vector3 NewSpawnBallLocation;
    // Uses a prefab template so it can be called
    public GameObject Ball;
    public GameObject BallPrefab;
    public ScriptCamera Camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created.
    void Start()
    {
        ScoreNumberText.text = TotalScore.ToString();
        LevelNumberText.text = TotalScore.ToString();
    }


    // Update is called once per frame
    void Update()
    {
        // Teleports the ball to the next level
        if (Ball != null && Ball.transform.position.y <= 0 && Counter == 1)
        {
            NewSpawnBallLocation = new Vector3(224f, 36f, -104f);
            // Roatets the camera the right way for new ball
            // Spawns a ball at the new location and sets the degrees to face the right way
            GameObject NewBall = Instantiate(BallPrefab, NewSpawnBallLocation, Quaternion.Euler(0f, 0f, 0f));
            // gameObject refers to this ball instance that is at the start of the game
            Destroy(Ball);
            Ball = NewBall;
            // Gets the new balls vector for the camera to follow
            Camera.Ball = NewBall.transform;
            level++;
            LevelNumberText.text = level.ToString();
            Counter++;
        }
        else if (Ball != null && Ball.transform.position.y <= 0 && Counter == 2)
        {
            NewSpawnBallLocation = new Vector3(-206.3f, 35f, -103f);
            // Roatets the camera the right way for new ball
            // Spawns a ball at the new location and sets the degrees to face the right way
            GameObject NewBall = Instantiate(BallPrefab, NewSpawnBallLocation, Quaternion.Euler(0f, 0f, 0f));
            // gameObject refers to this ball instance that is at the start of the game
            Destroy(Ball);
            Ball = NewBall;
            // Gets the new balls vector for the camera to follow
            Camera.Ball = NewBall.transform;
            level++;
            LevelNumberText.text = level.ToString();
            Counter++;
        }
        else if (Ball != null && Ball.transform.position.y <= 0 && Counter == 3)
        {
            SceneManager.LoadScene("SceneMainMenu");
        }
    }
    
    // Creates custom function AddScore to be called by the pins.
    public void AddScore(int AddPoints)
    {
        TotalScore = TotalScore + AddPoints;
        // Gets the text of ScoreNumberText and converts the integer Score to string so it can display the integer.
        ScoreNumberText.text = TotalScore.ToString();
    }

    // Custom function that takles points away for the enemy to use.
    public void SubtractScore(int SubtractPoints)
    {
        TotalScore = TotalScore - SubtractPoints;
        ScoreNumberText.text = TotalScore.ToString();
    }
}
