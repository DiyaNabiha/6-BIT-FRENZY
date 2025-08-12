using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Win : MonoBehaviour
{
    [SerializeField] GameObject winmenu;
    Audio audioManager;
    CoinManager coinManager; // Add a reference to the GameManager

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<Audio>();
        coinManager = FindObjectOfType<CoinManager>(); // Find the GameManager instance in the scene
    }

    public void Home()
    {
        StartCoroutine(LoadMenuWithDelay());
       // audioManager.PlaySFX(audioManager.BTN);
    }

    IEnumerator LoadMenuWithDelay()
    {
        yield return new WaitForSeconds(0f);
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
        if (audioManager != null)
        {
          //  audioManager.PlaySFX(audioManager.BTN);
        }
    }

    private void Update()
    {
        CheckWinCondition();
    }

    private bool gameWon = false;

    public void CheckWinCondition()
    {
        Debug.Log("CheckWinCondition() called.");
        if (/* player has reached the goal */ true && !gameWon)
        {
            WinGame();
            gameWon = true;
        }
    }

    private void WinGame()
    {
        Debug.Log("WinGame() called.");
        
        if (coinManager != null)
        {
            coinManager.OnGameWon(); // Call the OnGameWon function here
        }

        if (winmenu != null)
        {
            winmenu.SetActive(true);
        }

        Time.timeScale = 0;
    }
}