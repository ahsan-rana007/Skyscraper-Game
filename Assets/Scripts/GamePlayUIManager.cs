using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GamePlayUIManager : MonoBehaviour
{
    public static GamePlayUIManager instance;
    public GameObject Gameover;
    public GameObject Levelcomplete;

    public GameObject practiceCanvas;
    public Text targetText;
    public Text levelText;

    public GameObject loadingPanel;
    public Text loadingtext;
    public Image cameraBG;
    public Image previousBG;
    public Sprite[] backGround;
    int bgCount;
    public GameObject exitPanel;
    void Awake()
    {
        if(instance == null){
            instance = this;
        }
        else{
            Destroy(instance);
        }
        bgCount = 0;
    }
    public void PracticeCanvasOn(){
        practiceCanvas.SetActive(true);
    }

    public IEnumerator BGChange(){
        previousBG.sprite = cameraBG.sprite;
        cameraBG.gameObject.GetComponent<Animator>().SetBool("C",true);
        yield return new WaitForSeconds(0.5f);
        cameraBG.sprite = backGround[bgCount];
        yield return new WaitForSeconds(0.5f);
        cameraBG.gameObject.GetComponent<Animator>().SetBool("C",false);
        bgCount++;
        if(bgCount == backGround.Length){
            bgCount = 0;
        }
    }
    public void UpdateUI(){
        levelText.text = GameConfiguration.GetLevelNum().ToString();
        targetText.text = (GameConfiguration.GetLevelNum() * 10).ToString(); 
    }
    public void PracticeCanvasOff(){
        practiceCanvas.SetActive(false);
    }
	public void GameFailed()
	{
        Gameover.SetActive(true);
        Time.timeScale= 0;
        //Input.backButtonLeavesApp = false;
  //      if(GHAdsManager.instance){
		//	GHAdsManager.instance.ShowInterstitial();
		//}
  //      if (GHAnalyticsManager.instance)
  //      {
  //          GHAnalyticsManager.instance.LogEvent("Level_Failed");
  //      }
        soundManager.soundinstance.GameOverPlay();
    }
    public void Win()
    {
        Levelcomplete.SetActive(true);
    }
    public void Home()
    {
        //if (GHAnalyticsManager.instance)
        //{
        //    GHAnalyticsManager.instance.LogEvent(GHAnalyticsManager.PlaceHolder.HomeButton);
        //}
        //Gameover.SetActive(false);
        Time.timeScale=1;
        StartCoroutine(loadingNow(1));
    }
    public void Retry()
    {
        //if (GHAnalyticsManager.instance)
        //{
        //    GHAnalyticsManager.instance.LogEvent(GHAnalyticsManager.PlaceHolder.RestartButton);
        //}
        //Gameover.SetActive(false);
        Time.timeScale=1;
        StartCoroutine(loadingNow(2));
    }
    public void next()
    {
        //if (GHAnalyticsManager.instance)
        //{
        //    GHAnalyticsManager.instance.LogEvent(GHAnalyticsManager.PlaceHolder.NextButton);
        //}
        Time.timeScale=1;
        StartCoroutine(loadingNow(2));
    }
    
    public void ExitPanelYes(){
        ExitPanelOff();
        soundManager.soundinstance.ButtonClickSound();
        Application.Quit();
    }
    public void ExitPanelNo(){
        ExitPanelOff();
        soundManager.soundinstance.ButtonClickSound();
        GameManager.instance.escapeTrigger = true;    
    }
    public IEnumerator loadingNow(int sceneNum)
	{
		loadingPanel.SetActive(true);
        yield return new WaitForSeconds(1);
		loadingtext.text = Random.Range(1,55).ToString();
		yield return new WaitForSeconds(1);
		loadingtext.text =  Random.Range(55,85).ToString();
		yield return new WaitForSeconds(1);
  //      if(GHAdsManager.instance && GameConfiguration.GetLoadingCount()==0){
		//	GHAdsManager.instance.ShowInterstitial();
  //          GameConfiguration.SetLoadingCount(GameConfiguration.GetLoadingCount()+1);
  //          if(GameConfiguration.GetLoadingCount() >= 2){
  //              GameConfiguration.SetLoadingCount(0);
  //          }
		//}
		loadingtext.text =  Random.Range(85,101).ToString();
		yield return new WaitForSeconds(1);
		SceneManager.LoadScene(sceneNum);
		
	}

    public void ExitPanelOn(){
        Time.timeScale = 0;
        soundManager.soundinstance.ButtonClickSound();
        exitPanel.SetActive(true);
    }

    public void ExitPanelOff(){
        Time.timeScale = 1;
        exitPanel.SetActive(false);
    }
}
