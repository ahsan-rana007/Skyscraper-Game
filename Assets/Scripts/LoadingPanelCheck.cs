using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingPanelCheck : MonoBehaviour
{
    public BannerAdUnity bannerAdUnity;
    public InterstitialAdsUnity interstitialAdsUnity;
    private void Start()
    {
        interstitialAdsUnity.ShowAd();
        bannerAdUnity.settingsButtonPressed();        
    }
}
