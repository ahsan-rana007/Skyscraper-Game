using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class soundManager : MonoBehaviour
{
    public AudioClip mainMenuClip;
    public AudioClip gamePlayClip;
    public AudioClip butttonClickSound;
    public AudioClip gameCompleteSound;
    public AudioClip gameOverSound;
    public AudioSource otherAudioSource;
    public AudioSource mainAudioSource;
    public static soundManager soundinstance;
    // Start is called before the first frame update
    private void Awake()
    {
        if(soundinstance != null & soundinstance != this)
        {
            Destroy(this.gameObject);
            return ;
        }
        soundinstance = this;
        DontDestroyOnLoad(gameObject);
        UpdateSettings();
    }

    void UpdateSettings(){
        
        if(GameConfiguration.GetSound() == 0){
            MuteOther();
        }
        else{
            UnMuteOther();
        }
        if(GameConfiguration.GetMusic() == 0){
            MuteMainAudio();
        }
        else{
            UnMuteMainAudio();
        }
    }

    public void MainMenuBG(){
        mainAudioSource.clip = mainMenuClip;
        mainAudioSource.Play();
    }
   
    public void GamePlayBG(){
        mainAudioSource.clip = gamePlayClip;
        mainAudioSource.Play();
    }

    public void MuteMainAudio(){
        mainAudioSource.mute = true;
        
    }

    public void UnMuteMainAudio(){
        mainAudioSource.mute = false;
        
    }

    public void ButtonClickSound(){
        otherAudioSource.clip = butttonClickSound;
        otherAudioSource.Play();
    }
    public void GameCompletePlay(){
        otherAudioSource.clip = gameCompleteSound;
        otherAudioSource.Play();
    }
    
    public void GameOverPlay(){
        otherAudioSource.clip = gameOverSound;
        otherAudioSource.Play();
    }

    public void MuteOther(){
        otherAudioSource.mute= true;
        
    }

    public void UnMuteOther(){
        otherAudioSource.mute = false;
       
    }
}
