using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MovingCube : MonoBehaviour
{
    public static MovingCube CurrentCube { get; private set; }
    public static MovingCube LastCube { get; private set; }
    public MoveDirection MoveDirection { get; set; }

    [SerializeField]
    private float moveSpeed = 1f;


    private void OnEnable()
    {
       

            if (LastCube == null)
                LastCube = GameObject.Find("Start").GetComponent<MovingCube>();
            CurrentCube = this;
            GetComponent<Renderer>().material.color = GetRandomColor();
            transform.localScale = new Vector3(LastCube.transform.localScale.x, transform.localScale.y, LastCube.transform.localScale.z);

    
    }
    private Color GetRandomColor()
    {
        return new Color(UnityEngine.Random.Range(0, 1f), UnityEngine.Random.Range(0, 1f), UnityEngine.Random.Range(0, 1f));
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }
    internal void Stop()
    {
        moveSpeed = 0;
        // float hangover = transform.position.z - LastCube.transform.position.z;
        float hangover = GetHangover();
        //Debug.Log("drawhag");

        float max = MoveDirection == MoveDirection.Z ? LastCube.transform.localScale.z : LastCube.transform.localScale.x;
        if (Mathf.Abs(hangover)>= max)
        {
            if (!GameManager.instance.gameCompletionTrigger)
            {
                GameManager.instance.gameCompletionTrigger = true;
                LastCube = null;
                CurrentCube = null;
                GamePlayUIManager.instance.GameFailed();
            }
            
            //SceneManager.LoadScene(1);
        }
        else{
             float direction = hangover > 0 ? 1f : -1f;
            //Debug.Log("drawhag");

            if (MoveDirection == MoveDirection.Z)
                SplitCubeOnZ(hangover, direction);
            else
                SplitCubeOnX(hangover, direction);
            //Debug.Log("drawhag");

            LastCube = this;
        }
       
    }

    private float GetHangover()
    {

        if (MoveDirection == MoveDirection.Z)
            return transform.position.z - LastCube.transform.position.z;
        else
            return transform.position.x - LastCube.transform.position.x;
    }

    private void SplitCubeOnX(float hangover, float direction)
    {
        float newXSize = LastCube.transform.localScale.x - Mathf.Abs(hangover);
        float FallingBlockSize = transform.localScale.x - newXSize;

        float newXPosition = LastCube.transform.position.x + (hangover / 2);
        transform.localScale = new Vector3(newXSize, transform.localScale.y, transform.localScale.z);
        transform.position = new Vector3(newXPosition, transform.position.y, transform.position.z);

        float cubeEdge = transform.position.x + (newXSize / 2f * direction);
        float FallingBlockXPosition = cubeEdge + FallingBlockSize / 2f * direction;

        //var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        // sphere.transform.position = new Vector3(transform.position.x, transform.position.y, cubeEdge);
        // sphere.transform.localScale = Vector3.one * 0.1f;

        SpwanDropCube(FallingBlockXPosition, FallingBlockSize);
    }
    private void SplitCubeOnZ(float hangover, float direction)
    {
       // Debug.Log("drawhag");


        float newZSize = LastCube.transform.localScale.z - Mathf.Abs(hangover);
        float FallingBlockSize = transform.localScale.z - newZSize;

        float newZPosition = LastCube.transform.position.z + (hangover / 2);
        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, newZSize);
        transform.position = new Vector3(transform.position.x, transform.position.y, newZPosition);

        float cubeEdge = transform.position.z + (newZSize / 2f * direction);
        float FallingBlockZPosition = cubeEdge + FallingBlockSize / 2f* direction;

       //var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
       // sphere.transform.position = new Vector3(transform.position.x, transform.position.y, cubeEdge);
       // sphere.transform.localScale = Vector3.one * 0.1f;

        SpwanDropCube(FallingBlockZPosition, FallingBlockSize);
    }
    private void SpwanDropCube(float FallingBlockZPosition, float FallingBlockSize)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        //zDebug.Log("drawhag");

        if (MoveDirection == MoveDirection.Z)
        {
            cube.transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, FallingBlockSize);
            cube.transform.position = new Vector3(transform.position.x, transform.position.y, FallingBlockZPosition);
        }
        else
        {
            cube.transform.localScale = new Vector3(FallingBlockSize, transform.localScale.y, transform.localScale.z);
            cube.transform.position = new Vector3(FallingBlockZPosition, transform.position.y, transform.position.z);
        }
        cube.AddComponent<Rigidbody>();
        cube.GetComponent<Renderer>().material.color = GetComponent<Renderer>().material.color;
        Destroy(cube.gameObject, 1f);
    }
    // Update is called once per frame
    void Update()
    {
       if(MoveDirection==MoveDirection.Z)

        transform.position += transform.forward * Time.deltaTime * moveSpeed;
       else
            transform.position += transform.right * Time.deltaTime * moveSpeed;
    }
}
