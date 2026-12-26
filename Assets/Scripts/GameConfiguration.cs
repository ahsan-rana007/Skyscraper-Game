using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameConfiguration 
{ 
   public static int GetMode(){
       return PlayerPrefs.GetInt("Mode",0);
   }

   public static void SetMode(int num){
       PlayerPrefs.SetInt("Mode", num);
   }
   public static int GetLevelNum(){
       return PlayerPrefs.GetInt("LevelNum",1);
   }
   public static void SetLevelNum(int num){
       PlayerPrefs.SetInt("LevelNum",num);
   }

    public static int GetSound(){
        return PlayerPrefs.GetInt("Sound",1);
    }

    public static void SetSound(int num){
        PlayerPrefs.SetInt("Sound", num);
    }

    public static int GetMusic(){
        return PlayerPrefs.GetInt("Music",1);
    }

    public static void SetMusic(int num){
        PlayerPrefs.SetInt("Music",num);
    }
   
    public static void SetScore(int num){
        PlayerPrefs.SetInt("Score",num);
    }

    public static int GetScore(){
        return PlayerPrefs.GetInt("Score",0);
    }

    public static void SetLoadingCount(int num){
        PlayerPrefs.SetInt("LoadingCount",num);
    }

    public static int GetLoadingCount(){
        return PlayerPrefs.GetInt("LoadingCount",0);
    }
}
