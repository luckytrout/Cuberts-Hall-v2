using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorInteract : MonoBehaviour
{
    [SerializeField] private TransitionManager transitionManager;
    [SerializeField] private GameObject nextRoom;
    [SerializeField] private GameObject nextRoomCamera;
    private bool characterNear;
    private bool playerCanMove;
    

    // Start is called before the first frame update
    void Start()
    {
        characterNear = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(characterNear && playerCanMove){
            if(Input.GetKeyDown(KeyCode.E) && nextRoom != null){
                transitionManager.DoorTransition(nextRoom, nextRoomCamera);
            }
        }

    }

    public void OnTriggerEnter(){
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
}
