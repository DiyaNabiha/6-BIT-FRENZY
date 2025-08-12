using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR // Add this
using UnityEditor; // Add this
#endif




public class Scene : MonoBehaviour
{ 
    
     public GameObject Gamepannel;
     // public GameObject pausepannel;
     Audio audioManager;
      private void Awake()
      {
        audioManager=GameObject.FindGameObjectWithTag("Audio").GetComponent<Audio>();
      }

    

   public void NewGame()
   {
       //audioManager.PlaySFX(audioManager.BTN);
       SceneManager.LoadScene("Profile");
   }
     
     public void Continue()
     {
           SceneManager.LoadScene("ProfileSelection");
     }
     public void Exit()
    {
        audioManager.PlaySFX(audioManager.BTN);

        #if UNITY_EDITOR
       
        EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    public void  Game1()
    {
        //audioManager.PlaySFX(audioManager.BTN);
        SceneManager.LoadScene("SampleScene");
    }
     public void  Game2()
    {
      //audioManager.PlaySFX(audioManager.BTN);
        SceneManager.LoadScene("Racing");
    }
     public void  Game3()
    {
      //audioManager.PlaySFX(audioManager.BTN);
        SceneManager.LoadScene("Puzzle");
    }
     public void  Game4()
    {
      //audioManager.PlaySFX(audioManager.BTN);
        SceneManager.LoadScene("Space Shooter");
    }
     public void  Game5()
    {
      //audioManager.PlaySFX(audioManager.BTN);
        SceneManager.LoadScene("Sliding puzzle");
    }
     public void  Game6()
    {
     // audioManager.PlaySFX(audioManager.BTN);
        SceneManager.LoadScene("endlessrunner");
    }
    public  void Setting()
    {
        audioManager.PlaySFX(audioManager.BTN);
         SceneManager.LoadScene("Setting");
    }
     public void back()
     {
        audioManager.PlaySFX(audioManager.BTN);
        SceneManager.LoadScene("Menu");
     }
  
     


 
}
