using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement1 : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    private Vector3 playerVelocity;
    private bool groundedPlayer;
    [SerializeField] public float playerSpeed = 1.0f;
    [SerializeField] private float walkSpeed = 1.0f;
    [SerializeField] private float runSpeed = 1.5f;
    private float gravityValue = -9.81f;
    public bool canMove;
    //public bool canInteract;
    [HideInInspector] public Vector3 move;

    [SerializeField] private Animator anim;
    [SerializeField] private Transform mainCamera;

    private void Start()
    {
        //gameObject.transform.position = new Vector3(-11, 0,-3);
    }

    private void OnEnable() {
        canMove = true;
    }

    void Update()
    {


        if(canMove){
            Move();
        }else{
            Idle();
            /*if(Input.GetKey(KeyCode.E)){
                canInteract = false;
                canMove = false;
                StartCoroutine(InteractPause());
            }*/
        }
    }

    void Move(){
        groundedPlayer = controller.isGrounded;
        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
        }

        ////////
        Vector3 forward = mainCamera.forward;
        Vector3 right = mainCamera.right;

        // Project them onto the horizontal plane (y = 0)
        forward.y = 0f;
        right.y = 0f;

        // Normalize to get only the direction
        forward.Normalize();
        right.Normalize();

        // Calculate the move vector based on input and camera orientation
        move = (forward * Input.GetAxis("Vertical") + right * Input.GetAxis("Horizontal")).normalized;


        controller.Move(move * Time.deltaTime * playerSpeed);

        if (move != Vector3.zero && !(Input.GetKey(KeyCode.LeftShift)))
        {
            //Walking
            gameObject.transform.forward = move;
            Walk();
        }else if(move != Vector3.zero && Input.GetKey(KeyCode.LeftShift)){
            //Running
            gameObject.transform.forward = move;
            Run();
        }else if(move == Vector3.zero){
            //Idle
            Idle();
        }

        // Changes the height position of the player..
        /*if (Input.GetButtonDown("Jump") && groundedPlayer)
        {
            playerVelocity.y += Mathf.Sqrt(jumpHeight * -3.0f * gravityValue);
        }*/

        playerVelocity.y += gravityValue * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    public void Idle(){
        anim.SetFloat("Speed" , 0, 0.1f, Time.deltaTime);
    }

    private void Walk(){
        playerSpeed = walkSpeed;
        anim.SetFloat("Speed", 0.25f, 0.1f, Time.deltaTime);
    }

    private void Run(){
        playerSpeed = runSpeed;
        anim.SetFloat("Speed", 0.5f, 0.1f, Time.deltaTime);
    }

    

    /*IEnumerator InteractPause(){
        anim.SetTrigger("Interact");

        yield return new WaitForSeconds(2);

        canInteract = true;
        canMove = true;
    }*/
}