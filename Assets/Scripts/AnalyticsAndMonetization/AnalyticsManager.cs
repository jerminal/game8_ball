using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using Firebase.Analytics;
using Facebook.Unity;
using AppsFlyerSDK;
using System;
using System.Globalization;
//using GameAnalyticsSDK;

public class AnalyticsManager : MonoBehaviour
{
    public static AnalyticsManager Instance;

    //private Amplitude amplitude;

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
        //InitializeAmplitude();

        //Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {
        //    var dependencyStatus = task.Result;
        //    if (dependencyStatus == Firebase.DependencyStatus.Available)
        //    {
        //        // Create and hold a reference to your FirebaseApp,
        //        // where app is a Firebase.FirebaseApp property of your application class.
        //        var app = Firebase.FirebaseApp.DefaultInstance;

        //        // Set a flag here to indicate whether Firebase is ready to use by your app.
        //    }
        //    else
        //    {
        //        UnityEngine.Debug.LogError(System.String.Format(
        //          "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
        //        // Firebase Unity SDK is not safe to use here.
        //    }
        //});

        //AppMetrica Init?        
    }

    private void Start()
    {
        //GameAnalytics.Initialize();

        //BaseTenjin instance = Tenjin.getInstance("FTNSVXSVBJYARJM4HPHM8X9PYIPDWO1V");
        //instance.Connect();

        //DateTimeFormatInfo dfi = DateTimeFormatInfo.CurrentInfo;
        //DateTime today = new DateTime();
        //today = DateTime.Today;
        //Calendar cal = dfi.Calendar;

        //amplitude.setOnceUserProperty("cohort_day", cal.GetDayOfYear(today));
        //amplitude.setOnceUserProperty("cohort_week", cal.GetWeekOfYear(today, dfi.CalendarWeekRule, dfi.FirstDayOfWeek));
        //amplitude.setOnceUserProperty("cohort_month", cal.GetMonth(today));

        //amplitude.setOnceUserProperty("user_type", "sandbox");

        ////marketing_source
    }

    //private void InitializeAmplitude()
    //{
    //    amplitude = Amplitude.Instance;
    //    amplitude.logging = true;
    //    amplitude.init("48c67f2fafd4a434cc286cf1e4cb9c95");
    //}

    private void InitializeFacebook()
    {
        if (FB.IsInitialized)
        {
            FB.ActivateApp();
        }
        else
        {
            //Handle FB.Init
            FB.Init(() =>
            {
                FB.ActivateApp();
            });
        }
    }

    public void LogEvent(string eventName)
    {
        Debug.Log("Event was logged: " + eventName);
        //FirebaseAnalytics.LogEvent(eventName);
        FB.LogAppEvent(eventName);
        //amplitude.logEvent(eventName);
        //GameAnalytics.NewDesignEvent(eventName);
        AppMetrica.Instance.ReportEvent(eventName);
        AppsFlyer.sendEvent(eventName, new Dictionary<string, string>());
    }

    public void LogEventWithPropertyInt(string eventName, string eventKey, int eventValue)
    {
        var parameters = new Dictionary<string, object>();
        parameters[eventKey] = eventValue;

        //FirebaseAnalytics.LogEvent(eventName, eventKey, eventValue);
        FB.LogAppEvent(eventName, null, parameters);
        //amplitude.logEvent(eventName, parameters);
        AppMetrica.Instance.ReportEvent(eventName, parameters);

        //var parametersAF = new Dictionary<string, string>();
        //parametersAF[eventKey] = eventValue.ToString();

        //AppsFlyer.sendEvent(eventName, parametersAF);
        AppsFlyer.sendEvent(eventName + "_" + eventKey + "_" + eventValue, new Dictionary<string, string>());
    }

    //public void LogEventWithPropertyString(string eventName, string eventKey, string eventValue)
    //{
    //    var parameters = new Dictionary<string, object>();
    //    parameters[eventKey] = eventValue;

    //    var parameters_strings = new Dictionary<string, string>();
    //    parameters_strings[eventKey] = eventValue;

    //    FirebaseAnalytics.LogEvent(eventName, eventKey, eventValue);
    //    FB.LogAppEvent(eventName, null, parameters);
    //    amplitude.logEvent(eventName, parameters);
    //    //AppsFlyer.trackRichEvent(eventName, parameters_strings);
    //    //
    //}
}
