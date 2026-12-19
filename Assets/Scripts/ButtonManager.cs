using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{

    // Start is called before the first frame update
    /*void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }*/

    public void StartGame(){
        SceneManager.LoadScene(sceneName:"MainScene");
    }

    public void ShowCredits(){

    }

    public void ExitGame(){
        #if UNITY_STANDALONE
        Application.Quit();
        #endif
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void ExitToMenu(){
        SceneManager.LoadScene(sceneName:"TitleScene");
    }
}
