using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerArtInteract : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    [SerializeField] private PlayerMovement1 playerMovement;
    private bool characterNear;
    private bool playerIsPainting;
    [SerializeField] private GameObject drawableUI;
    [SerializeField] private GameObject artCamera;
    [SerializeField] private GameObject roomCamera;
    [SerializeField] private GameObject drawableSceneRender;
    [HideInInspector] public bool interactedWith;

    // Start is called before the first frame update
    void Start()
    {
        interactedWith = false;
        characterNear = false;
        playerIsPainting = false;
        artCamera.SetActive(false);
        drawableUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(characterNear && playerMovement.canMove && !playerIsPainting){
            uiManager.setText("Press 'E' to paint");
            if(Input.GetKeyDown(KeyCode.E)){
                //Fix position of player and prepare for interaction
                playerMovement.canMove = false;
                playerIsPainting = true;
                //change to art camera and enable drawable UI
                drawableUI.SetActive(true);
                artCamera.SetActive(true);
                roomCamera.SetActive(false);
                drawableSceneRender.SetActive(true);
                interactedWith = true;
            }
        }else if(playerIsPainting){
            if(Input.GetKeyDown(KeyCode.E))
            {
                playerIsPainting = false;
                playerMovement.canMove = true;
                //change to room camera, turn off art camera and drawable UI
                drawableUI.SetActive(false);
                artCamera.SetActive(false);
                roomCamera.SetActive(true);
            }else if (Input.GetKeyDown(KeyCode.Escape))
            {
                playerIsPainting = false;
                drawableUI.SetActive(false);
                artCamera.SetActive(false);
                roomCamera.SetActive(true);
            }
        }
    }

    private void OnTriggerStay(Collider other) {
       if(other.gameObject.tag == "Player"){
        characterNear = true;
       }
    }

    private void OnTriggerExit(Collider other){
        if(other.gameObject.tag == "Player"){
            characterNear = false;
            uiManager.clearAllText();
        }
        
    }
}
