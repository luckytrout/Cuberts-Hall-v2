using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject ESCPanel;
    [SerializeField] private PlayerMovement1 playerMovement;
    public TMP_Text dialogueText;
    public TMP_Text spaceToSkipText;
    public GameObject introSet;
    [HideInInspector] public Color32 Cubert = new Color32(255, 255, 129, 255);
    [HideInInspector] public Color32 Carpet1 = new Color32(241, 160, 118, 255);

    [HideInInspector] public bool voicingOver;
    //public IntroManager introManager;
    [SerializeField] private Animator playerAnim;
    
    // Start is called before the first frame update
    void Start()
    {
        voicingOver = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)){
            if (!(introSet.activeInHierarchy) && (!(ESCPanel.activeInHierarchy)))
            {
                openEscapeMenu();
            }
            else if(!(introSet.activeInHierarchy) && (ESCPanel.activeInHierarchy))
            {
                closeEscapeMenu();
            }
        }
    }

    public void toggleEscapeMenu(){
        ESCPanel.SetActive(!ESCPanel.activeInHierarchy);
        playerMovement.canMove = !(playerMovement.canMove);
    }
    public void openEscapeMenu()
    {
        ESCPanel.SetActive(true);
        playerMovement.canMove = false;
    }
    public void closeEscapeMenu()
    {
        ESCPanel.SetActive(false);
        playerMovement.canMove = true;
    }

    public IEnumerator DialogueAndWait(float waitTime, string lineText, Color32 color)
    {
        voicingOver = true;
        dialogueText.text = lineText;
        dialogueText.color = color;
        yield return new WaitForSeconds(waitTime);
        voicingOver = false;
    }

    public void clearAllText(){
        dialogueText.text = " ";
        spaceToSkipText.text = " ";
    }

    public void setText(string text){
        dialogueText.text = text;
        dialogueText.color = Color.white;
    }

    public void setSpaceToSkipText(string text = "(Use SPACEBAR to skip...)"){
        spaceToSkipText.text = text;
    }
}
