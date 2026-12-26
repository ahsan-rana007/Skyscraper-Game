using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreText : MonoBehaviour
{
    public static ScoreText instance;
    public  int score;
    private Text text;
    private int count = 1;

    public Text gameOverText;
   
    void Awake(){
        if(instance == null){
            instance = this;
        }
        else{
            Destroy(instance);
        }
    }
    private void Start()
    {
        text = GetComponent<Text>();
        

        GameManager.OnCubeSpawned += GameManager_OnCubeSpawned;
    }
    private void OnDestroy()
    {
        GameManager.OnCubeSpawned -= GameManager_OnCubeSpawned;
    }
    private void GameManager_OnCubeSpawned()
    {
        

        //Camera Movement
        if(score == count * 10){
              GameManager.instance.MoveCamera_Random();
              count += 1;
              Debug.Log("Random_Called");
        }
        else{
              GameManager.instance.MoveCamera();
        }
      
        //Set text
        text.text = "Score: " + score;
        if((score == (GameConfiguration.GetLevelNum()*10)-1) && GameConfiguration.GetMode() == 1){
            GameManager.instance.spawnConrol = true;
        }
        
        //Win Condition for Mode 2
        if(score == (GameConfiguration.GetLevelNum()*10) && GameConfiguration.GetMode() == 1)
        {
            GameManager.instance.touchControl = false;
            
            Debug.Log("score" + score);
            StartCoroutine(GameManager.instance.WinCoroutine());
            
        }
       
        //BG Condition
        if(score % 20 == 0){
            StartCoroutine(GamePlayUIManager.instance.BGChange());
        }
        

        //MainMenu Prefs for Mode 1
        if(GameConfiguration.GetScore()< (score-1) && GameConfiguration.GetMode()==0){
            GameConfiguration.SetScore(score-1);
            gameOverText.text = "High Score : " + GameConfiguration.GetScore().ToString();
        }
        else if(GameConfiguration.GetScore()> (score-1) && GameConfiguration.GetMode()==0){
            gameOverText.text = "Your Score : " + (score-1);
        }
        else{
            gameOverText.text = "Better Luck Next Time";
        }

        score++;
       
    }

    
}
