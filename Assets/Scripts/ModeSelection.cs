using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ModeSelection : MonoBehaviour
{

    public GameObject survivalMode, practiceMode;
    void Start(){
        ModeSelected(GameConfiguration.GetMode());    
    }
    public void ModeSelected(int num){
        if(num==0){
            survivalMode.GetComponent<Outline>().enabled = true;
            practiceMode.GetComponent<Outline>().enabled = false;
           
        }
        else{
            survivalMode.GetComponent<Outline>().enabled = false;
            practiceMode.GetComponent<Outline>().enabled = true;
            
        }
        MainMenuManager.instance.BtnClickSound();
        GameConfiguration.SetMode(num);
       
    }

    public void countineBtnClicked(){
      StartCoroutine(loadingDelay());
      MainMenuManager.instance.BtnClickSound();
        //if (GHAnalyticsManager.instance)
        //{
        //    GHAnalyticsManager.instance.LogEvent("Mode_Next_Button_Clicked");
        //}
    }

    IEnumerator loadingDelay(){
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(MainMenuManager.instance.loadingNow());
        
    }
    public void HomeBtnClicked(){
        StartCoroutine(ModeSelecionReverse());
        MainMenuManager.instance.BtnClickSound();
        
    }

    IEnumerator ModeSelecionReverse(){
        GetComponent<Animator>().SetBool("Mode",true);
        yield return new WaitForSeconds(3);
        gameObject.SetActive(false);
    }
}
