using Facebook.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class facebookManager : MonoBehaviour
{
    private void Awake()
    {
        //FB.Init(SetInit, onHideUnity);
        if(!FB.IsInitialized)
        {
            FB.Init(() =>
            {
                if (FB.IsInitialized)
                    FB.ActivateApp();
                else
                    print("could not initialize");  
            },
            isGameShown =>
            {
                if(!isGameShown)
                    Time.timeScale = 0f;
                else
                    Time.timeScale = 1.0f;
            });
        }
    }
}
