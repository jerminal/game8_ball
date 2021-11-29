using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DebugScript : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    public static void LogDebugMessage()
    {
        Debug.Log("DebugMessage");
    }

    private void Update()
    {
        _text.text = "AF: ConvData - " + AppsFlyerObjectScript.Instance.convData + ", DevKey - " + AppsFlyerObjectScript.Instance.devKey +
            ";   Purchaser: " + PurchaserScript.Instance.initData;
    }

    //private void Start()
    //{
    //    PlayerPrefs.DeleteAll();
    //}

    //private void Update()
    //{
    //    _text.text = Time.frameCount.ToString();

    //    if (Time.frameCount == 1000)
    //    {
    //        Applovin.Instance.ShowInterstitial();
    //        AnalyticsManager.Instance.LogEvent("Test");
    //    }
    //}
}
