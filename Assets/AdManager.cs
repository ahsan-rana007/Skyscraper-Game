using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdManager : MonoBehaviour
{
    public enum PlaceHolders
    {
        loading, settingPanel
    }

    public PlaceHolders placeHolders;

    private void OnEnable()
    {
        //if (CrossPromoController.instance)
        //{
        //    switch (placeHolders)
        //    {
        //        case PlaceHolders.loading:
        //            CrossPromoController.instance.ShowCrossPromo(CrossPromoController.Placement.loading);
        //            break;
        //        case PlaceHolders.settingPanel:
        //            CrossPromoController.instance.ShowCrossPromo(CrossPromoController.Placement.settingPanel);
        //            break;
        //    }
        //}
    }

    private void OnDisable()
    {
        //if (CrossPromoController.instance)
        //{
        //    CrossPromoController.instance.HideCrossPromo();
        //}
    }
}
