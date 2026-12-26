using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
	// Start is called before the first frame update
	public static MainMenuManager instance;
	public GameObject  loadingPanel;
	public Image soundImage, musicImage;
	public Sprite tick;
	public Sprite tick1;

	public Text loadingtext;
	private bool soundoff;
	private bool musicoff;

	public GameObject rateUsPanel;
	public GameObject modeSelectionPanel;

	public GameObject moreGamesPanel;
	public GameObject settingPanel;
	public GameObject exitPanel;
	bool escapeTrigger;
	public Text displayText;

	void Awake(){
		escapeTrigger = true;
		if(instance == null){
			instance = this;
		}
		else{
			Destroy(instance);
	
		}
		soundManager.soundinstance.MainMenuBG();
		DisplayText();
		//if(GHAdsManager.instance){
		//	GHAdsManager.instance.ShowBanner();
		//}
  //      if (GHAnalyticsManager.instance)
  //      {
		//	GHAnalyticsManager.instance.LogEvent(GHAnalyticsManager.PlaceHolder.MainMenuScene);
  //      }
	}
	
	public IEnumerator loadingNow()
	{
		loadingPanel.SetActive(true);
		yield return new WaitForSeconds(1);
		loadingtext.text = Random.Range(1,25).ToString();
		yield return new WaitForSeconds(1);
		loadingtext.text =  Random.Range(25,45).ToString();
		yield return new WaitForSeconds(1);
		loadingtext.text =  Random.Range(45,65).ToString();
		yield return new WaitForSeconds(1);
		loadingtext.text =  Random.Range(65,85).ToString();
		yield return new WaitForSeconds(1);
		//if(GHAdsManager.instance){
		//	GHAdsManager.instance.ShowInterstitial();
		//}
		loadingtext.text =  Random.Range(85,101).ToString();
		yield return new WaitForSeconds(1);
		SceneManager.LoadScene(2);
		
	}
	public void BtnClickSound()
    {
		soundManager.soundinstance.ButtonClickSound();
	}
	
	public void Play()
	{
		modeSelectionPanel.SetActive(true);
   //     if (GHAnalyticsManager.instance)
   //     {
			//GHAnalyticsManager.instance.LogEvent(GHAnalyticsManager.PlaceHolder.PlayButton);
   //     }
		//BtnClickSound();
	}

	public void ModeSelectionCotinue(){
		StartCoroutine(loadingNow());
        
	}
	public void MoreGames()
	{
		Application.OpenURL("https://play.google.com/store/apps/developer?id=story+saver+for+instagram+video+downloader+venom");
		moreGamesPanel.SetActive(false);
	}
	public void MoreGamesBtn(){
		moreGamesPanel.SetActive(true);
		moreGamesPanel.GetComponent<Animator>().SetBool("MGames", false);
	}
	public void MoreGames_No(){
		StartCoroutine(MoreGames_Delay());
	}

	public void QuitApp()
	{
		Application.Quit();
	}
	IEnumerator MoreGames_Delay(){
		moreGamesPanel.GetComponent<Animator>().SetBool("MGames", true);
		yield return new WaitForSeconds(1.5f);
		moreGamesPanel.SetActive(false);
	}
	public void PrivacyPolicy()
	{
   //     if (GHAdsManager.instance)
   //     {
			//GHAdsManager.instance.PrivacyPolicy();
   //     }
   //     if (GHAnalyticsManager.instance)
   //     {
			//GHAnalyticsManager.instance.LogEvent(GHAnalyticsManager.PlaceHolder.PrivacyButton);
   //     }
		//Application.OpenURL("https://sites.google.com/view/hyper-loop-privacy-policy/home");
	}
	public void RateUs()
	{
        Application.OpenURL("market://details?id=" + Application.productName);
		rateUsPanel.SetActive(false);
	}
	
	public void RateUsbtn(){
		rateUsPanel.SetActive(true);
		rateUsPanel.GetComponent<Animator>().SetBool("RateUs", false);
	}

	public void RateUs_No(){
		StartCoroutine(RateUs_Delay());
	}

	IEnumerator RateUs_Delay(){
		rateUsPanel.GetComponent<Animator>().SetBool("RateUs", true);
		yield return new WaitForSeconds(2f);
		rateUsPanel.SetActive(false);
	}

	public void SettingButtonClicked(){
		StartCoroutine(SettingPanelDelay());
	}

	IEnumerator SettingPanelDelay(){
		settingPanel.SetActive(true);
		settingPanel.GetComponent<Animator>().SetBool("setting",false);
		yield return new WaitForSeconds(1);
		//if (GHAnalyticsManager.instance)
		//{
		//	GHAnalyticsManager.instance.LogEvent(GHAnalyticsManager.PlaceHolder.SettingButton);
		//}
		//if (GHAdsManager.instance){
		//	GHAdsManager.instance.ShowInterstitial();
		//}
		
	}
	public void SetttingClosed(){
		StartCoroutine(SettingPanelDelay_2());
		
	}

	IEnumerator SettingPanelDelay_2(){
		
		settingPanel.GetComponent<Animator>().SetBool("setting",true);
		yield return new WaitForSeconds(1);
		settingPanel.SetActive(false);
	}
	
	void DisplayText(){
		displayText.text = "High Score:"+ GameConfiguration.GetScore().ToString()+"\n"
							+"Level No:"+ GameConfiguration.GetLevelNum().ToString();
	}

	void ExitPanelShow(){
		BtnClickSound();
		rateUsPanel.SetActive(false);
		moreGamesPanel.SetActive(false);
		settingPanel.SetActive(false);
		exitPanel.SetActive(true);
	}
	public void ExitPanel_No(){
		exitPanel.SetActive(false);
		escapeTrigger = true;
		BtnClickSound();
	}
	public void ExitPanel_Yes(){
		exitPanel.SetActive(false);
		BtnClickSound();
		//if (GHAnalyticsManager.instance)
		//{
		//	GHAnalyticsManager.instance.LogEvent(GHAnalyticsManager.PlaceHolder.ExitButton);
		//}
		Application.Quit();
	}
	void FixedUpdate(){
		//if(Input.GetKeyDown(KeyCode.Escape)&& escapeTrigger){
		//	escapeTrigger = false;
		//	ExitPanelShow();
		//}
	}
}
