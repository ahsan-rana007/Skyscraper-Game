using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectableCube : MonoBehaviour
{
    
    void OnTriggerEnter(Collider col){
        if(col.tag == "SpawnedCube"){
            Debug.Log("Triggered");
            GameManager.instance.MoveCamera_Random2();
        }
    }
}
