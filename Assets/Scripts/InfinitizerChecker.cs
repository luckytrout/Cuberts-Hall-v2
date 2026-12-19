using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfinitizerChecker : MonoBehaviour
{
    [SerializeField] private int hallCount = 0;
    [SerializeField] private GameObject Spawn;
    [SerializeField] private GameObject mazeHall;
    [SerializeField] private GameObject baseHall;
    [SerializeField] private GameObject baseHall2;
    [SerializeField] private GameObject greenWindowHall;
    [SerializeField] private GameObject redWindowHall;
    [SerializeField] private GameObject doorHall1;
    [SerializeField] private GameObject doorHall2;

    void Start()
    {
        //hallCount = 3;
        ChangeHall(hallCount);
    }

    // Update is called once per frame
    /*void Update()
    {
        
    }*/

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == ("Player"))
        {
            other.gameObject.transform.position = Spawn.transform.position;
            Debug.Log(other.gameObject.transform.position + " to " + Spawn.transform.position);
            hallCount++;
            Debug.Log("Room " + hallCount);

            ChangeHall(hallCount);
        }
    }

    public void ChangeHall(int count){

        switch(count){
            case 0:
                DisableAllHalls();
                baseHall.SetActive(true);
                baseHall2.SetActive(true);
                break;
            case 3:
                DisableAllHalls();
                doorHall1.SetActive(true);
                break;
            case 4:
                DisableAllHalls();
                mazeHall.SetActive(true);
                break;
            case 5:
                DisableAllHalls();
                doorHall2.SetActive(true);
                break;
            case 6:
                DisableAllHalls();
                greenWindowHall.SetActive(true);
                break;
            case 8:
                DisableAllHalls();
                redWindowHall.SetActive(true);
                break;
            default:
                AlternateBaseHalls();
                break;
        }
    }

    public void DisableAllHalls(){
        mazeHall.SetActive(false);
        baseHall.SetActive(false);
        baseHall2.SetActive(false);
        greenWindowHall.SetActive(false);
        redWindowHall.SetActive(false);
        doorHall1.SetActive(false);
        doorHall2.SetActive(false);
    }

    public void DisableOtherHalls(){
        mazeHall.SetActive(false);
        greenWindowHall.SetActive(false);
        redWindowHall.SetActive(false);
        doorHall1.SetActive(false);
        doorHall2.SetActive(false);
    }

    public void AlternateBaseHalls(){
        DisableOtherHalls();
        if(baseHall.activeInHierarchy == baseHall2.activeInHierarchy){
            baseHall2.SetActive(true);
            baseHall.SetActive(false);
        }
        baseHall.SetActive(!(baseHall.activeInHierarchy));
        baseHall2.SetActive(!(baseHall2.activeInHierarchy));
    }
}
