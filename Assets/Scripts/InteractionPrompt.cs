using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionPrompt : MonoBehaviour
{
    [SerializeField] private GameObject windowCamera;
    [SerializeField] private GameObject mainCamera;
    [SerializeField] private GameObject PseudoWindow;
    [SerializeField] private GameObject redWindowHall;
    [SerializeField] private GameObject greenWindowHall;
    [SerializeField] private GameObject redRoom;
    [SerializeField] private GameObject greenRoom;
    private bool playerCanMove;

    private bool characterNear;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(characterNear && playerCanMove){
            if(Input.GetKeyDown(KeyCode.E)){
                if(PseudoWindow.activeInHierarchy){
                    mainCamera.SetActive(!mainCamera.activeInHierarchy);
                    windowCamera.SetActive(!windowCamera.activeInHierarchy);
                }else{
                    PseudoWindow.SetActive(!PseudoWindow.activeInHierarchy);
                    mainCamera.SetActive(!mainCamera.activeInHierarchy);
                    windowCamera.SetActive(!windowCamera.activeInHierarchy);
                }
            }else if(windowCamera.activeInHierarchy && (Input.GetKeyDown(KeyCode.Escape))){
                windowCamera.SetActive(false);
                mainCamera.SetActive(true);
                PseudoWindow.SetActive(false);
            }
        }
    }

    void OnEnable()
    {
        characterNear = false;
        playerCanMove = false;
        ResetPseudoWindow();
        Debug.Log("OnEnabled()", gameObject);

        if(redWindowHall.activeInHierarchy){
            redRoom.SetActive(true);
            greenRoom.SetActive(false);
        }else if(greenWindowHall.activeInHierarchy){
            greenRoom.SetActive(true);
            redRoom.SetActive(false);
        }
    }

    private void OnTriggerStay(Collider other) {
       if(other.gameObject.tag == "Player"){
        characterNear = true;
        playerCanMove = other.gameObject.GetComponent<PlayerMovement1>().canMove;
       }
    }

    private void OnTriggerExit(Collider other){
        if(other.gameObject.tag == "Player"){
            characterNear = false;
        }
        
    }

    private void ResetPseudoWindow(){
        windowCamera.SetActive(false);
        PseudoWindow.SetActive(false);
        redRoom.SetActive(false);
        greenRoom.SetActive(false);
    }
}
