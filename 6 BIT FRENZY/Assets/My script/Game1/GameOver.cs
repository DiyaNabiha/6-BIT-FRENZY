using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;


public class GameOver : MonoBehaviour
{
     Audio audioManager;
      private void Awake()
      {
        audioManager=GameObject.FindGameObjectWithTag("Audio").GetComponent<Audio>();
      }

 public void Retry()
 {
   
   SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
          Time.timeScale = 1;
    audioManager.PlaySFX(audioManager.BTN);
 }
 public void Menu()
 {
  
    SceneManager.LoadScene("Menu");
     audioManager.PlaySFX(audioManager.BTN);
 }
}
