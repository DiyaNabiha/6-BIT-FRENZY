using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{


    public GameObject pausemenu;
     Audio audioManager;
      private void Awake()
      {
        audioManager=GameObject.FindGameObjectWithTag("Audio").GetComponent<Audio>();
      }

    // Start is called before the first frame update

      public void Pausebtn()
     {
        
        pausemenu.SetActive(true);
           Time.timeScale = 0;
         audioManager.PlaySFX(audioManager.BTN);  


     }

     public void Resume()
     {
        
        pausemenu.SetActive(false);
           Time.timeScale = 1; 
           audioManager.PlaySFX(audioManager.BTN);

     }
     public void Home()
     {
         
        SceneManager.LoadScene("Menu");
           Time.timeScale = 1;
            audioManager.PlaySFX(audioManager.BTN);

     }
     public void Retry()
     {
       
       SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
          Time.timeScale = 1;
          audioManager.PlaySFX(audioManager.BTN);

     }
     
}
