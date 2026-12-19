using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroManager : MonoBehaviour
{
    //public GameObject introSet;
    [SerializeField] private UIManager uiManager;
    private string[] introDialogueArray;
    private int[] dialogueTimer;
    private Color32[] dialogueColor;
    private int conversationCounter = 0;
    [SerializeField] private GameObject CubertDoll;
    //[SerializeField] private GameObject mainScene;
    //[SerializeField] private Animator crossfade;
    [SerializeField] private Animator introAnim;
    private bool transitioning = false;
    [SerializeField] private TransitionManager transitionManager;
    
    // Start is called before the first frame update
    void Start()
    {
       
        //crossfade.gameObject.SetActive(true);
        //introSet.SetActive(true);
        CubertDoll.transform.position = new Vector3(0, 1.04f, 98.5f);
        CubertDoll.transform.rotation = Quaternion.Euler(0,180,0);
        introAnim.SetTrigger("StartWave");

        uiManager.voicingOver = false;
        introDialogueArray = new string[] {"Hey!", "My name is Cubert.", "Lorem Ipsum"};
        dialogueTimer = new int[] {3, 3, 3};
        dialogueColor = new Color32[] {uiManager.Cubert, uiManager.Cubert, uiManager.Cubert};
        //mainScene.SetActive(false);
        //coroutine = PrintAndWait
        //StartCoroutine(coroutine);
    }

    // Update is called once per frame
    void Update()
    {
        if(uiManager.voicingOver == false && !(transitioning) ){
            uiManager.setSpaceToSkipText(); //sets to default text
            if(Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E)){
                if(conversationCounter != 2){
                    StartCoroutine(uiManager.DialogueAndWait(dialogueTimer[conversationCounter], introDialogueArray[conversationCounter], dialogueColor[conversationCounter]));
                    conversationCounter++;
                }else{
                    transitioning = true;
                    transitionManager.IntroTransitionToMainScene();
                }
            }else if(Input.GetKeyDown(KeyCode.Space)){
                 //skip to main game
                transitioning = true;
                transitionManager.IntroTransitionToMainScene();
            }
        }else{
            uiManager.setSpaceToSkipText(" ");
        }
    }

    /*public void TransitionToMainScene(){
        transitioning = true;
        StartCoroutine(LoadTransition());
    }

    IEnumerator LoadTransition(){
        uiManager.clearAllText();
        crossfade.SetTrigger("Start");

        yield return new WaitForSeconds(2);

        mainScene.SetActive(true);
        introSet.SetActive(false);
        crossfade.SetTrigger("Fade Out");
    }*/

}
