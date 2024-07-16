using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Globalization;
//using AppsFlyerSDK;

public class AnalyticsManagerSc : MonoBehaviour
{
    /// <summary>
    /// ////////////////
    /// </summary>

    [SerializeField] private string _tenjinKey;
    //BaseTenjin tenjinInstance;

    public static AnalyticsManagerSc Instance;

    void Awake()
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

        InitializeFacebook();
    }

    private void Start()
    {
        InitializeFirebase();
        //TenjinConnect();

        // AppsFlyerObjectScript.Instance._OnLogAnalyticsEvent.AddListener(LogEventFromAF);
    }

    private void OnDestroy()
    {
        // AppsFlyerObjectScript.Instance._OnLogAnalyticsEvent.RemoveListener(LogEventFromAF);
    }

    //void OnApplicationPause(bool pauseStatus)
    //{
    //    if (!pauseStatus)
    //    {
    //        TenjinConnect();
    //    }
    //}

    private static void InitializeFirebase()
    {
        // Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        // {
        //     var dependencyStatus = task.Result;
        //     if (dependencyStatus == Firebase.DependencyStatus.Available)
        //     {
        //         // Create and hold a reference to your FirebaseApp,
        //         // where app is a Firebase.FirebaseApp property of your application class.
        //         var app = Firebase.FirebaseApp.DefaultInstance;
        //
        //         // Set a flag here to indicate whether Firebase is ready to use by your app.
        //     }
        //     else
        //     {
        //         UnityEngine.Debug.LogError(System.String.Format(
        //           "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
        //         // Firebase Unity SDK is not safe to use here.
        //     }
        // });
    }

    private void InitializeFacebook()
    {
        // if (FB.IsInitialized)
        // {
        //     FB.ActivateApp();
        // }
        // else
        // {
        //     FB.Init(() =>
        //     {
        //         FB.ActivateApp();
        //     });
        // }
    }

    //public void TenjinConnect()
    //{
    //    tenjinInstance = Tenjin.getInstance(_tenjinKey);

    //    // Sends install/open event to Tenjin
    //    tenjinInstance.Connect();
    //}

    public void LogEvent(string eventName)
    {
        //Debug.Log("Event was logged: " + eventName);
        // FirebaseAnalytics.LogEvent(eventName);
        // FB.LogAppEvent(eventName);
        // AppMetrica.Instance.ReportEvent(eventName);
        //tenjinInstance.SendEvent(eventName);
        //AppsFlyer.sendEvent(eventName, new Dictionary<string, string>());
    }

    public void LogEventWithPropertyInt(string eventName, string eventKey, int eventValue)
    {
        var parameters = new Dictionary<string, object>();
        parameters[eventKey] = eventValue;

        // FirebaseAnalytics.LogEvent(eventName, eventKey, eventValue);
        // FB.LogAppEvent(eventName, null, parameters);
        // AppMetrica.Instance.ReportEvent(eventName, parameters);
        //tenjinInstance.SendEvent(eventName, eventValue.ToString());
        //AppsFlyer.sendEvent(eventName + "_" + eventKey + "_" + eventValue, new Dictionary<string, string>());
    }

    public void LogEventPurchase(float price, string currency)
    {
        // FB.LogPurchase(price, currency);
        // FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventPurchase);
        // AppMetrica.Instance.ReportEvent("Purchased");

        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        //eventValues.Add(AFInAppEvents.CURRENCY, currency);
        //eventValues.Add(AFInAppEvents.REVENUE, price.ToString());
        //eventValues.Add("af_quantity", "1");
        //AppsFlyer.sendEvent(AFInAppEvents.PURCHASE, eventValues);
        //AppsFlyer.sendEvent(AFInAppEvents.PURCHASE, new Dictionary<string, string>());
    }

    public void LogEventStartTrial()
    {
        // FB.LogAppEvent("StartTrial");
        // FirebaseAnalytics.LogEvent("StartTrial");
        // AppMetrica.Instance.ReportEvent("StartTrial");

        //AppsFlyer.sendEvent("af_start_trial", new Dictionary<string, string>());
    }

    private void LogEventFromAF(string name)
    {
        LogEvent(name);
    }

    //public void LogEventWithPropertyString(string eventName, string eventKey, string eventValue)
    //{
    //    var parameters = new Dictionary<string, object>();
    //    parameters[eventKey] = eventValue;

    //    var parameters_strings = new Dictionary<string, string>();
    //    parameters_strings[eventKey] = eventValue;

    //    FirebaseAnalytics.LogEvent(eventName, eventKey, eventValue);
    //    FB.LogAppEvent(eventName, null, parameters);//    
    //}

    //public void LogCompleteTutorialEvent()
    //{
    //    if (!PlayerPrefs.HasKey("CompletedTutorial"))
    //    {
    //        PlayerPrefs.SetInt("CompletedTutorial", 1);
    //        FB.LogAppEvent(AppEventName.CompletedTutorial);
    //    }
    //}

    //public void LogAchieveLevelEvent()
    //{
    //    if (!PlayerPrefs.HasKey("AchievedLevel"))
    //    {
    //        PlayerPrefs.SetInt("AchievedLevel", 1);
    //        FB.LogAppEvent(AppEventName.AchievedLevel);
    //    }
    //}

    //public void LogUnlockAchievementEvent()
    //{
    //    if (!PlayerPrefs.HasKey("UnlockedAchievement"))
    //    {
    //        PlayerPrefs.SetInt("UnlockedAchievement", 1);
    //        FB.LogAppEvent(AppEventName.UnlockedAchievement);
    //    }
    //}
}
