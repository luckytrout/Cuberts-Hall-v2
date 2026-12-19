using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShapePuzzleInteract : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    [SerializeField] private PlayerMovement1 playerMovement;
    [SerializeField] private GameObject shape;
    private bool characterNear;
    private static int solveCounter = 0;
    private static bool solved = false;

    [SerializeField] private GameObject capsule1;
    [SerializeField] private GameObject capsule2;
    [SerializeField] private GameObject capsule3;
    [SerializeField] private GameObject capsule4;
    [SerializeField] private GameObject capsule5;
    [SerializeField] private GameObject capsule6;
    [SerializeField] private GameObject cubertHat;
    //[SerializeField] private GameObject roomCamera;

    // Start is called before the first frame update
    void Start()
    {
        resetCapsules();
        characterNear = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (characterNear && playerMovement.canMove && !solved)
        {
            uiManager.setText("Press 'E' to interact");
            if (Input.GetKeyDown(KeyCode.E))
            {
                SolvePuzzle();
                Debug.Log(solveCounter);
                //Fix position of player and prepare for interaction
                //playerMovement.canMove = false;
                //change to art camera and enable drawable UI
            }
        }
        /*else
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape))
            {
                playerMovement.canMove = true;
                //change to room camera, turn off art camera and drawable UI
                //roomCamera.SetActive(true);
            }
        }*/
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            characterNear = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            characterNear = false;
            uiManager.clearAllText();
        }

    }

    private void SolvePuzzle()
    {
        switch (solveCounter)
        {
            case 0:
                if (shape.name == "square")
                {
                    solveCounter++;
                    capsule1.SetActive(true);
                }
                else
                {
                    resetCapsules();
                    solveCounter = 0;
                }
                break;
            case 1:
                if (shape.name == "square")
                {
                    capsule2.SetActive(true);
                    solveCounter++;
                }
                else
                {
                    resetCapsules();
                    solveCounter = 0;
                }
                break;
            case 2:
                if (shape.name == "square")
                {
                    capsule3.SetActive(true);
                    solveCounter++;
                }
                else
                {
                    resetCapsules();
                    solveCounter = 0;
                }
                break;
            case 3:
                if (shape.name == "square")
                {
                    capsule4.SetActive(true);
                    solveCounter++;
                }
                else
                {
                    resetCapsules();
                    solveCounter = 0;
                }
                break;
            case 4:
                if (shape.name == "octagon")
                {
                    capsule5.SetActive(true);
                    solveCounter++;
                }
                else
                {
                    resetCapsules();
                    solveCounter = 0;
                }
                break;
            case 5:
                if (shape.name == "mobius")
                {
                    capsule6.SetActive(true);
                    cubertHat.SetActive(true);
                    solveCounter++;
                    solved = true;
                }
                else
                {
                    resetCapsules();
                    solveCounter = 0;
                }
                break;
            default:
                break;
        }
    }

    private void resetCapsules()
    {
        capsule1.SetActive(false);
        capsule2.SetActive(false);
        capsule3.SetActive(false);
        capsule4.SetActive(false);
        capsule5.SetActive(false);
        capsule6.SetActive(false);
    }
}
