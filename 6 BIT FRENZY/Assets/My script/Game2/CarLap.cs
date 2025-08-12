using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class CarLap : MonoBehaviour
{
    // Public variables set in the Inspector
    public GameObject winmenu;
    public GameObject gameOverPanel; // The UI Panel that appears when an AI car wins
    public IndividualLapDisplay lapDisplay;
    public int totalLaps = 3;

    // Private variables for lap and checkpoint tracking
    private int passedCheckPointNumber = 0;
    private int numberOfPassedcheckpoints = 0;
    private float timeAtLastPassedCheckPoint = 0;
    private int lapsCompleted = 0;
    private int carPosition = 0;
    private bool isRaceCompleted = false;

    // Coroutine variables for the position text
    public Text carpositiontext;
    private bool isHideroutinRunning = false;
    private float hideUIDelayTime = 0f;

    public event Action<CarLap> OnPassCheckpoint;

    void Start()
    {
        // Check if a lap display has been assigned
        if (lapDisplay != null)
        {
            UpdateLapUI();
        }
    }

    public void SetCarPosition(int position)
    {
        carPosition = position;
    }

    public int GetNumberOfCheckPointsPassed()
    {
        return numberOfPassedcheckpoints;
    }

    public float GetTimeAtLastCheckPoint()
    {
        return timeAtLastPassedCheckPoint;
    }

    public bool IsRaceCompleted()
    {
        return isRaceCompleted;
    }

    IEnumerator ShowPositionCO(float delayUntilHidePosition)
    {
        hideUIDelayTime += delayUntilHidePosition;
        if (carpositiontext != null)
        {
            carpositiontext.text = carPosition.ToString();
            carpositiontext.gameObject.SetActive(true);
        }
        
        if (!isHideroutinRunning)
        {
            isHideroutinRunning = true;
            yield return new WaitForSeconds(hideUIDelayTime);
            if (carpositiontext != null)
            {
                carpositiontext.gameObject.SetActive(false);
            }
            isHideroutinRunning = false;
            hideUIDelayTime = 0f;
        }
    }

    void UpdateLapUI()
    {
        if (lapDisplay != null)
        {
            lapDisplay.SetLapText($"LAP {lapsCompleted}/{totalLaps}");
        }
    }

    void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.CompareTag("CheckPoint"))
        {
            if (IsRaceCompleted()) return;
            
            Checkpoint checkpoint = collider2D.GetComponent<Checkpoint>();
            if (checkpoint != null && passedCheckPointNumber + 1 == checkpoint.checkPointNumber)
            {
                passedCheckPointNumber = checkpoint.checkPointNumber;
                numberOfPassedcheckpoints++;
                timeAtLastPassedCheckPoint = Time.time;

                if (checkpoint.isFinishLine)
                {
                    passedCheckPointNumber = 0;
                    lapsCompleted++;
                    Debug.Log($"Car {gameObject.name} completed Lap {lapsCompleted}");

                    // Corrected: Update UI for ALL cars that have a lap display
                    UpdateLapUI(); 
                    
                    if (lapsCompleted >= totalLaps)
                    {
                        isRaceCompleted = true;
                        
                        // Your requested logic: Check the tag to see if an AI car won.
                        if (gameObject.CompareTag("AI"))
                        {
                            Debug.Log($"AI car {gameObject.name} wins the race! Game Over.");
                            if (gameOverPanel != null)
                            {
                                gameOverPanel.SetActive(true);
                                Time.timeScale = 0; // Freeze the game
                            }
                        }
                        else // This is the player car
                        {
                            if (winmenu != null)
                            {
                                winmenu.SetActive(true);
                            }
                            else
                            {
                                Debug.LogError("CarLap: Win Menu GameObject is not assigned in the Inspector!");
                            }
                        }
                    }
                }
                
                OnPassCheckpoint?.Invoke(this);
                
                if (isRaceCompleted)
                {
                    StartCoroutine(ShowPositionCO(100f));
                }
                else
                {
                    StartCoroutine(ShowPositionCO(1.5f));
                }
            }
        }
    }
}