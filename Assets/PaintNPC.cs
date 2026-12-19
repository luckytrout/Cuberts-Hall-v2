using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaintNPC : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    [SerializeField] private BlendShapeLoop animateNPC;
    [SerializeField] private PlayerMovement1 playerMovement;
    private bool characterNear;
    private bool playerIsTalking;
    private bool noMoreDialogue = false;
    private int conversationCounter;
    private string[] dialogueArray;
    private int[] dialogueTimer;
    private Color32[] dialogueColor;
    private int dialogueTree;
    [SerializeField] private GameObject artInteract;
    [SerializeField] private DrawViewController drawViewController;


    // Start is called before the first frame update
    void Start()
    {
        characterNear = false;
        playerIsTalking = false;

        //Reset UI Manager and set Dialogue for NPC
        uiManager.voicingOver = false;
        //First interaction dialogue when player interacts with NPC
        dialogueArray = new string[] { "Hey there, stepped in to see what I'm up to?",
                                "What are you?", "Carpet!"};
        dialogueTimer = new int[] { 1, 1, 1 };
        dialogueColor = new Color32[] {uiManager.Carpet1, uiManager.Cubert, uiManager.Carpet1};
        conversationCounter = 0;
        dialogueTree = 0;
        // disallow player to paint
        artInteract.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        if(characterNear && playerMovement.canMove && !playerIsTalking && !noMoreDialogue){
            uiManager.setText("Press 'E' to talk");
            if(Input.GetKeyDown(KeyCode.E)){
                //Fix position of player and prepare for interaction
                playerIsTalking = true;
                playerMovement.canMove = false;
                animateNPC.carpet1Open();
                //transitionManager.DoorTransition(nextRoom, nextRoomCamera);
            }
        }

        if(playerIsTalking && uiManager.voicingOver == false){
            if(Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E)){
                if(conversationCounter < dialogueArray.Length){
                    StartCoroutine(uiManager.DialogueAndWait(dialogueTimer[conversationCounter], dialogueArray[conversationCounter], dialogueColor[conversationCounter]));
                    conversationCounter++;
                }else{
                    switch (dialogueTree)
                    {
                        case 0:
                            //second time talking
                            dialogueArray = new string[] {
                                "Would you care to join me?",
                                "You're welcome to paint on that blank canvas there.",
                                "I'll think about it, thank you.",
                                "But please! Don't feel pressured to.",
                                "Put as much effort as YOU want into it."};
                            dialogueTimer = new int[] { 1, 1, 1, 1, 1};
                            dialogueColor = new Color32[] { uiManager.Carpet1, uiManager.Carpet1, uiManager.Cubert, uiManager.Carpet1, uiManager.Carpet1};
                            dialogueTree++;
                            break;
                        case 1:
                            dialogueArray = new string[] { "Paint as much as you'd like!" };
                            dialogueTimer = new int[] { 1 };
                            dialogueColor = new Color32[] { uiManager.Carpet1 };
                            dialogueTree++;
                            artInteract.SetActive(true);
                            break;
                        case 2:
                            if (drawViewController.PlayerColored)
                            {
                                dialogueArray = new string[] { "Thanks for giving it a try!",
                                    "You can leave your painting whenever you feel it's finished!",
                                    "Don't worry, I'll keep it safe until you come back!" };
                                dialogueTimer = new int[] { 1, 1, 1 };
                                dialogueColor = new Color32[] { uiManager.Carpet1, uiManager.Carpet1, uiManager.Carpet1 };
                                dialogueTree = 3; // out to default
                            }
                            else
                            {
                                dialogueArray = new string[] { "There's plenty of stuff here to get inspired by!" };
                                dialogueTimer = new int[] { 1 };
                                dialogueColor = new Color32[] { uiManager.Carpet1 };
                                dialogueTree = 2;
                            }
                            
                            break;
                        default:
                            noMoreDialogue = true;
                            break;

                    }
                    conversationCounter = 0;
                    playerIsTalking = false;
                    playerMovement.canMove = true;
                    animateNPC.carpet1Close();
                }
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
