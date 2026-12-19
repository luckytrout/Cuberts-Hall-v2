using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransitionManager : MonoBehaviour
{

    [SerializeField] private Animator crossfade;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameObject mainScene;
    [SerializeField] private GameObject mainCamera;
    [SerializeField] private GameObject introSet;
    [HideInInspector] public bool transitioning = false;
    [SerializeField] private PlayerMovement1 playerMovement1;

    [SerializeField] private GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        //for intro
        mainScene.SetActive(false);
        crossfade.gameObject.SetActive(true);
        introSet.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if(transitioning){
            playerMovement1.canMove = false;
        }
    }

    public void IntroTransitionToMainScene(){
        transitioning = true;
        StartCoroutine(LoadTransition1());
    }

    public void DoorTransition(GameObject nextRoomSpawn, GameObject roomCamera){
        transitioning = true;
        StartCoroutine(LoadTransition2(nextRoomSpawn, roomCamera));
    }


    IEnumerator LoadTransition1(){
        uiManager.clearAllText();
        crossfade.SetTrigger("Start");

        yield return new WaitForSeconds(2);

        mainScene.SetActive(true);
        introSet.SetActive(false);
        crossfade.SetTrigger("Fade Out");
        transitioning = false;
        playerMovement1.canMove = true;
    }

    // Transition for entering new room from main hall
    IEnumerator LoadTransition2(GameObject nextRoomSpawn, GameObject roomCamera){
        uiManager.clearAllText();
        crossfade.SetTrigger("Start");

        yield return new WaitForSeconds(2);
        
        //transition to new place
        player.transform.position = nextRoomSpawn.transform.position;
        // change cameras
        mainCamera.SetActive(!mainCamera.activeSelf);
        roomCamera.SetActive(!roomCamera.activeSelf);
        
        crossfade.SetTrigger("Fade Out");
        transitioning = false;
        playerMovement1.canMove = true;
    }

    // Transition for entering from room back to main hall
    IEnumerator LoadTransition3(GameObject nextRoomSpawn, GameObject roomCamera){
        uiManager.clearAllText();
        crossfade.SetTrigger("Start");

        yield return new WaitForSeconds(2);
        
        //transition to new place
        player.transform.position = nextRoomSpawn.transform.position;
        // change cameras
        mainCamera.SetActive(true);
        roomCamera.SetActive(false);
        
        crossfade.SetTrigger("Fade Out");
        transitioning = false;
        playerMovement1.canMove = true;
    }

}
