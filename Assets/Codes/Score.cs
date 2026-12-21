using UnityEngine;
using TMPro;


[RequireComponent(typeof(TMP_Text))]

public class Score : MonoBehaviour
{
    /// <summary>
    /// Only one Score object; store in static
    public static Score singleScore;

    /// <summary>
    /// Goal score
    /// </summary>
    public int goalScore;
    
    /// <summary>
    /// Current score
    /// </summary>
    private int currentScore;

    /// <summary>
    /// Text component for displaying the current and highest score
    /// </summary>
    private TMP_Text scoreDisplay;
    
    
    /// <summary>
    /// Initialize Singleton and ScoreDisplay.
    /// </summary>
    void Start()
    {
        singleScore = this;
        
        // Display
        scoreDisplay = GetComponent<TMP_Text>();
        scoreDisplay.color = Color.red;// Start as red
        
        
        ScorePointsInternal(0);
    }
    
    
    /// <summary>
    /// Add points to the score
    /// </summary>
    /// <param name="points">Number of points to add to the score; can be positive or negative</param>
    public static void ScorePoints(int points)
    {
        singleScore.ScorePointsInternal(points);
    }
    
    /// <summary>
    /// Internal, non-static, version of ScorePoints
    /// </summary>
    /// <param name="delta"></param>
    private void ScorePointsInternal(int delta)
    {
        // Changes score and updates the .text field of scoreDisplay. 
        currentScore = currentScore + delta;
        
        scoreDisplay.text = "Goal: " + goalScore + "\n Money: " + currentScore;

        // Once goal is reached, turn goal into green
        if (currentScore > goalScore)
        {
            scoreDisplay.color = Color.green;
        }
    }

    
}

internal class scoreDisplay
{
}