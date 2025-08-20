using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour {

    //Note: This scene controller routine is used to move from one scene to other scene 
    //when the scenes are labeled: RedScene, BlueScene, GreenScene 
    //If you use different scene names, change the name of the method, and the scene name
    //For example: if you have scene named: Winter 
    //public void GoToWinter()
    //{
    //   SceneManage.LoadScene("Winter");
    //}


    //this method takes the movie to a scene labeled "RedScene"
	public void GoToHome()
    {
        SceneManager.LoadScene("Home");
    }

    //this method takes the movie to a scene labeled "BlueScene"
    public void GoToGame()
    {
        SceneManager.LoadScene("Game");
    }
//this method takes the movie to a scene labeled "BlueScene"
    public void GoToRules()
    {
        SceneManager.LoadScene("Rules");
    }
    //this method takes the movie to a scene labeled "BlueScene"
    public void GoToTrap()
    {
        SceneManager.LoadScene("Trap");
    }
   
}
