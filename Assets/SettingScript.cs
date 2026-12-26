using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingScript : MonoBehaviour
{
    public Sprite enableTick;
    public Sprite disableTick;
    public Image soundButton;
    public Image musicButton;
     
    void Start(){
        UpdaeUI();
    }
    void UpdaeUI(){
        if(GameConfiguration.GetMusic() == 0){
            musicButton.sprite = disableTick ;
            
        }
        else{
            musicButton.sprite = enableTick;
            
        }
        if(GameConfiguration.GetSound() == 0){
            soundButton.sprite = disableTick;
            
        }
        else{
            soundButton.sprite = enableTick; 
            
        }   
    }

    public void SoundBtnClicked(){
        if(GameConfiguration.GetSound() == 0){
            GameConfiguration.SetSound(1);
            soundManager.soundinstance.UnMuteOther();
        }
        else{
            GameConfiguration.SetSound(0);
            soundManager.soundinstance.MuteOther();
        }
        UpdaeUI();
    }

    public void MsicBtnClicked(){
        if(GameConfiguration.GetMusic() == 0){
            GameConfiguration.SetMusic(1);
            soundManager.soundinstance.UnMuteMainAudio();
        }
        else{
            GameConfiguration.SetMusic(0);
            soundManager.soundinstance.MuteMainAudio();
        }
        UpdaeUI();
    }



   
}
