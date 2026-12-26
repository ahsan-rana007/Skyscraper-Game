using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntAdManipulate : MonoBehaviour
{
    public InterstitialAdsUnity interstitialAdsUnity;
    // Start is called before the first frame update
    void Start()
    {
        interstitialAdsUnity.ShowAd();
    }

}
