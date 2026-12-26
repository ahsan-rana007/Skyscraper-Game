using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public static event Action OnCubeSpawned = delegate { };
    private CubeSpawner[] spawners;
    private int spawnerIndex;
    private CubeSpawner currentSpawner;
    public Renderer startingBoxMaterial;
    public FixedTouchField touchPad;
    public bool spawnConrol;
    public CameraFollow myCamera;
    public float cameraStep = 0.01f;
    private float cameraStepRandom = 0.1f;

    private float cameraStepRandom2 = 0.375f;
    public bool touchControl;
    public bool escapeTrigger;

    public bool gameCompletionTrigger;
    // Start is called before the first frame update
    private void Awake()
    {
        if(instance == null){
            instance = this;
        }
        else{
            Destroy(instance);
        }
        gameCompletionTrigger = false;
        spawners = FindObjectsOfType<CubeSpawner>();
        touchControl = true;
        spawnConrol = false;
        StartingBoxColor();
        escapeTrigger = true;
    }

    void Start(){
        //Input.backButtonLeavesApp = true;
        soundManager.soundinstance.GamePlayBG();
        Debug.Log(GameConfiguration.GetMode());
        if(GameConfiguration.GetMode() == 1){
            GamePlayUIManager.instance.PracticeCanvasOn();
            GamePlayUIManager.instance.UpdateUI();
        }  
        else{
            GamePlayUIManager.instance.PracticeCanvasOff();
        }  
    }
   public void MoveCamera()
    {
        
        myCamera.targetPos.y += cameraStep;
        myCamera.targetFollowPos.y += cameraStep;
      
    }
    
    public void MoveCamera_Random()
    {
        
        myCamera.targetPos.y += cameraStep;
        myCamera.targetFollowPos.y += cameraStepRandom;
      
    }
    public void MoveCamera_Random2()
    {
        
        myCamera.targetPos.y += cameraStep;
        myCamera.targetFollowPos.y += cameraStepRandom2;
      
    }
    
    void StartingBoxColor(){
       startingBoxMaterial.material.color =  new Color(UnityEngine.Random.Range(0, 1f), UnityEngine.Random.Range(0, 1f), UnityEngine.Random.Range(0, 1f));
    }
    
    private void Update()
    {
        if (touchPad.Pressed && touchControl)
        {
            if (MovingCube.CurrentCube != null) 
            MovingCube.CurrentCube.Stop();
            touchControl = false;
            StartCoroutine(touchDelay());
            spawnerIndex = spawnerIndex == 0 ? 1 : 0;
            currentSpawner = spawners[spawnerIndex];
            if(!spawnConrol){
             
                currentSpawner.SpwanCube();
            }
               OnCubeSpawned();
        }

        //if(Input.GetKeyDown(KeyCode.Escape) && escapeTrigger){
        //    escapeTrigger = false;
        //    GamePlayUIManager.instance.ExitPanelOn();
        //}
    }

    IEnumerator touchDelay(){
        yield return new WaitForSeconds(1f);
        touchControl = true;
    }

    public IEnumerator WinCoroutine(){
        if (!gameCompletionTrigger)
        {
            gameCompletionTrigger = true;
            Time.timeScale = 0;
            // Input.backButtonLeavesApp = false;
            soundManager.soundinstance.GameCompletePlay();
            yield return new WaitForSecondsRealtime(1f);
            GamePlayUIManager.instance.Win();
            //if (GHAdsManager.instance)
            //{
            //    GHAdsManager.instance.ShowInterstitial();
            //}
            //if (GHAnalyticsManager.instance)
            //{
            //    GHAnalyticsManager.instance.LogEvent("Level_Complete");
            //}
            GameConfiguration.SetLevelNum(GameConfiguration.GetLevelNum() + 1);
            
        }
            
    }
    
}
