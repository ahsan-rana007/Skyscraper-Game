using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField]
    private MovingCube cubePrefab;
    [SerializeField]
    private MoveDirection moveDirection;

    public void SpwanCube()
    {
        var cube = Instantiate(cubePrefab);
        if (MovingCube.LastCube != null && MovingCube.LastCube.gameObject != GameObject.Find("Start"))
        {
//            Debug.Log("draw");
            float x = moveDirection == MoveDirection.X ? transform.position.x : MovingCube.LastCube.transform.position.x;
            float z = moveDirection == MoveDirection.Z ? transform.position.z : MovingCube.LastCube.transform.position.z;

            cube.transform.position = new Vector3(x,
            MovingCube.LastCube.transform.position.y + cubePrefab.transform.localScale.y,
            z);
        }
        else
        {
            Debug.Log("draw");
            cube.transform.position = transform.position;
        }
        cube.MoveDirection = moveDirection;
    }
    private void OnDrawGizmos()
    {
        //Debug.Log("draw");
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, cubePrefab.transform.localScale);
    }
 
}
public enum MoveDirection
{
    X,
    Z
}