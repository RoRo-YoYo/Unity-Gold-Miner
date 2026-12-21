using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
        public static Timer singleTimer;
        private TMP_Text timerDisplay;
        
        public static bool isGameOver = false;   // Claw scripts check this

        // Set starting time in seconds
        public float timeRemaining = 90f; 
        public bool timerIsRunning = false;

        /// <summary>
        ///  Initialize 
        /// </summary>
        void Start()
        {
                singleTimer = this;
                timerIsRunning = true;
                
                isGameOver = false;                  // reset after a restart

                // Display
                timerDisplay = GetComponent<TMP_Text>();
        }
        private void Update()
        {
                if (timerIsRunning)
                {
                        if (timeRemaining > 0)
                        {
                                timeRemaining -= Time.deltaTime;
                                DisplayTime(timeRemaining);
                        }
                        else
                        {
                                //Debug.Log("Time has run out!");
                                timeRemaining = 0;
                                timerIsRunning = false;
                                //DisplayTime(timeRemaining);
                                isGameOver = true;
                                timerDisplay.text = "Time's up! Press Q to restart";
                        }
                }
                
                
                // Runs every frame, so it works after the game is over
                if (isGameOver && Keyboard.current.qKey.wasPressedThisFrame)
                {
                        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }
        }

        void DisplayTime(float timeToDisplay)
        {
                // Prevents negative values from displaying on the last frame
                if (timeToDisplay < 0)
                {
                        timeToDisplay = 0;
                }

                // Calculate minutes and seconds
                float minutes = Mathf.FloorToInt(timeToDisplay / 60);
                float seconds = Mathf.FloorToInt(timeToDisplay % 60);

                // Format as 00:00
                timerDisplay.text = "Timer: " + string.Format("{0:00}:{1:00}", minutes, seconds);
        }

}
