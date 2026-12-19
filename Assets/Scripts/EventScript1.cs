using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventScript1 : MonoBehaviour
{
    [SerializeField] private GameObject windowLight;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other){
        if (other.gameObject.tag == ("Player"))
        {
            windowLight.SetActive(false);
        }
    }

    public void OnTriggerExit(Collider other){
        if (other.gameObject.tag == ("Player"))
        {
            windowLight.SetActive(true);
        }
    }
}
