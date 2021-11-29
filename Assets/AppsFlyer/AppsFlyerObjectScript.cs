using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AppsFlyerSDK;
using UnityEngine.Events;
using System;

public enum ProVersionStatus
{
    None = 0,
    True = 1,
    False = 2
}

public class AnalyticsEvent : UnityEvent<string> { }

// This class is intended to be used the the AppsFlyerObject.prefab
public class AppsFlyerObjectScript : MonoBehaviour, IAppsFlyerConversionData
{
    // These fields are set from the editor so do not modify!
    //******************************//
    public string devKey;
    public string appID;
    public string UWPAppID;
    public bool isDebug;
    public bool getConversionData;
    //******************************//

    public static AppsFlyerObjectScript Instance { get; private set; }

    public bool _isSubscriptionIDValid;

    public ProVersionStatus Pro_Version
    {
        get
        {
            if (!PlayerPrefs.HasKey("P"))
            {
                return ProVersionStatus.None;
            }
            else
            {
                if (PlayerPrefs.GetString("P") == ProVersionStatus.True.ToString())
                {
                    return ProVersionStatus.True;
                }
                else if (PlayerPrefs.GetString("P") == ProVersionStatus.False.ToString())
                {
                    return ProVersionStatus.False;
                }
                else
                {
                    return ProVersionStatus.None;
                }
            }
        }
        set
        {
            PlayerPrefs.SetString("P", value.ToString());
        }
    }

    public string Subscription_Id
    {
        get
        {
            if (PlayerPrefs.HasKey("S_I"))
            {
                return PlayerPrefs.GetString("S_I");
            }
            else
            {
                return null;
            }
        }
        set
        {
            PlayerPrefs.SetString("S_I", value);
        }
    }

    public UnityEvent _OnProVersionPurchased = new UnityEvent();//
    public UnityEvent _OnProVersionCanceled = new UnityEvent();
    public AnalyticsEvent _OnLogAnalyticsEvent = new AnalyticsEvent();
    public UnityEvent _OnSubscriptionIDNeedsCheck = new UnityEvent();//

    public UnityEvent _OnDataReceived = new UnityEvent();

    public string convData;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(this);
    }

    void Start()
    {
#if UNITY_ANDROID
        devKey = "3mQcoP9LB7sYNspMbeddmR";
#elif UNITY_IOS
        devKey = "RXjBtpedAD9RkbRhqeiSHS";
#endif

        // These fields are set from the editor so do not modify!
        //******************************//
        AppsFlyer.setIsDebug(isDebug);
#if UNITY_WSA_10_0 && !UNITY_EDITOR
        AppsFlyer.initSDK(devKey, UWPAppID, getConversionData ? this : null);
#else
        AppsFlyer.initSDK(devKey, appID, getConversionData ? this : null);
#endif
        //******************************/

        AppsFlyer.startSDK();
    }

    void Update()
    {

    }

    // Mark AppsFlyer CallBacks
    public void onConversionDataSuccess(string conversionData)
    {
        convData = conversionData;//test

        if (Pro_Version == ProVersionStatus.True)
        {
            StartCoroutine(SendProVersionEvent());

            StartCoroutine(SendDataReceivedEvent());

            return;
        }

        AppsFlyer.AFLog("didReceiveConversionData", conversionData);
        Dictionary<string, object> conversionDataDictionary = AppsFlyer.CallbackStringToDictionary(conversionData);

        // add deferred deeplink logic here

        if ((Pro_Version == ProVersionStatus.None || Pro_Version == ProVersionStatus.False) && conversionDataDictionary.ContainsKey("pro_version"))
        {
            if (conversionDataDictionary["pro_version"].ToString() == "true")
            {
                Pro_Version = ProVersionStatus.True;
                StartCoroutine(SendProVersionEvent());//
                StartCoroutine(SendAnalyticsEvent("ProVersion_FirstStart"));//

                if (conversionDataDictionary.ContainsKey("subscription_id"))
                {
                    Subscription_Id = conversionDataDictionary["subscription_id"].ToString();

                    _OnSubscriptionIDNeedsCheck.Invoke();

                    //?
                }
            }
            else if (conversionDataDictionary["pro_version"].ToString() == "false")
            {
                Pro_Version = ProVersionStatus.False;
            }
            else
            {
                Pro_Version = ProVersionStatus.None;
            }
        }
        else if (Pro_Version == ProVersionStatus.None && !conversionDataDictionary.ContainsKey("pro_version"))
        {
            Pro_Version = ProVersionStatus.False;
        }

        StartCoroutine(SendDataReceivedEvent());
    }

    public void onConversionDataFail(string error)
    {
        AppsFlyer.AFLog("didReceiveConversionDataWithError", error);
    }

    public void onAppOpenAttribution(string attributionData)
    {
        AppsFlyer.AFLog("onAppOpenAttribution", attributionData);
        Dictionary<string, object> attributionDataDictionary = AppsFlyer.CallbackStringToDictionary(attributionData);
        // add direct deeplink logic here
    }

    public void onAppOpenAttributionFailure(string error)
    {
        AppsFlyer.AFLog("onAppOpenAttributionFailure", error);
    }

    public void CancelProVersion()
    {
        Pro_Version = ProVersionStatus.False;
        Subscription_Id = null;

        _OnProVersionCanceled.Invoke();
    }

    private IEnumerator SendProVersionEvent()
    {
        yield return new WaitForSeconds(0.5f);

        _OnProVersionPurchased.Invoke();
    }

    private IEnumerator SendDataReceivedEvent()
    {
        yield return new WaitForSeconds(0.5f);

        _OnDataReceived.Invoke();
    }

    private IEnumerator SendAnalyticsEvent(string eventName)
    {
        yield return new WaitForSeconds(3);

        _OnLogAnalyticsEvent.Invoke(eventName);
    }
}