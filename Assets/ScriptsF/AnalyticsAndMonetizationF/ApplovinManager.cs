using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ApplovinManager : MonoBehaviour
{
    /// <summary>
    /// ////////////////
    /// </summary>

    public static ApplovinManager Instance;    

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

        MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) => {
            // AppLovin SDK is initialized, start loading ads
        };

        MaxSdk.SetSdkKey("XaO4GRZSAmQUgWWBxwUFJaKnitb2-Q0tdW5eJbtKu97s2uFM_hty40h827N7XU8EaUnX42X__ZRMf5AqkU5yCJ");
        MaxSdk.InitializeSdk();
    }

    [SerializeField] private string _androidInterstitialId;
    [SerializeField] private string _androidRewardedId1;
    [SerializeField] private string _androidRewardedId2;
    [SerializeField] private string _androidBannerAdUnitId;

    [SerializeField] private string _iosInterstitialId;
    [SerializeField] private string _iosRewardedId1;
    [SerializeField] private string _iosRewardedId2;
    [SerializeField] private string _iosBannerAdUnitId;

    string interstitialId;
    int interstitialRetryAttempt;

    string rewardedId;
    int rewardedRetryAttempt;

    private bool NoAds
    {
        get
        {
            return PlayerPrefs.HasKey("NoAds");
        }
        set
        {
            PlayerPrefs.SetInt("NoAds", 1);
        }
    }

    private void Start()
    {
#if UNITY_ANDROID
        interstitialId = _androidInterstitialId;
        //rewardedId1 = _androidRewardedId1;
        //rewardedId2 = _androidRewardedId2;
        //bannerAdUnitId = _androidBannerAdUnitId;

#elif UNITY_IOS
        interstitialId = _iosInterstitialId;
        //rewardedId1 = _iosRewardedId1;
        //rewardedId2 = _iosRewardedId2;
        //bannerAdUnitId = _iosBannerAdUnitId;
#endif

        InitializeInterstitialAds();
        //InitializeRewardedAds();

        AppsFlyerObjectScript.Instance._OnProVersionPurchased.AddListener(RemoveAds);
        AppsFlyerObjectScript.Instance._OnProVersionCanceled.AddListener(CloseNoAds);
        PurchaserScript.Instance.subscriptionAvailability.AddListener(SwitchNoAds);
    }

    private void OnDestroy()
    {
        AppsFlyerObjectScript.Instance._OnProVersionPurchased.RemoveListener(RemoveAds);
        AppsFlyerObjectScript.Instance._OnProVersionCanceled.RemoveListener(CloseNoAds);
        PurchaserScript.Instance.subscriptionAvailability.RemoveListener(SwitchNoAds);
    }

    public void InitializeInterstitialAds()
    {
        // Attach callback
        MaxSdkCallbacks.OnInterstitialLoadedEvent += OnInterstitialLoadedEvent;
        MaxSdkCallbacks.OnInterstitialLoadFailedEvent += OnInterstitialFailedEvent;
        MaxSdkCallbacks.OnInterstitialAdFailedToDisplayEvent += InterstitialFailedToDisplayEvent;
        MaxSdkCallbacks.OnInterstitialHiddenEvent += OnInterstitialDismissedEvent;

        // Load the first interstitial
        LoadInterstitial();
    }

    private void LoadInterstitial()
    {
        MaxSdk.LoadInterstitial(interstitialId);
    }

    private void OnInterstitialLoadedEvent(string adUnitId)
    {
        // Interstitial ad is ready to be shown. MaxSdk.IsInterstitialReady(adUnitId) will now return 'true'

        // Reset retry attempt
        interstitialRetryAttempt = 0;
    }

    private void OnInterstitialFailedEvent(string adUnitId, int errorCode)
    {
        // Interstitial ad failed to load 
        // We recommend retrying with exponentially higher delays up to a maximum delay (in this case 64 seconds)

        interstitialRetryAttempt++;
        double retryDelay = Math.Pow(2, Math.Min(6, interstitialRetryAttempt));

        Invoke("LoadInterstitial", (float)retryDelay);
    }

    private void InterstitialFailedToDisplayEvent(string adUnitId, int errorCode)
    {
        // Interstitial ad failed to display. We recommend loading the next ad
        LoadInterstitial();
    }

    private void OnInterstitialDismissedEvent(string adUnitId)
    {
        // Interstitial ad is hidden. Pre-load the next ad
        LoadInterstitial();
    }

    public void ShowInterstitial()
    {
        if (MaxSdk.IsInterstitialReady(interstitialId) && !NoAds)
        {
            MaxSdk.ShowInterstitial(interstitialId);

            AnalyticsManagerSc.Instance.LogEvent("Interstitial");
        }
    }

    ///////////////////////

    public void InitializeRewardedAds()
    {
        // Attach callback
        MaxSdkCallbacks.OnRewardedAdLoadedEvent += OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.OnRewardedAdLoadFailedEvent += OnRewardedAdFailedEvent;
        MaxSdkCallbacks.OnRewardedAdFailedToDisplayEvent += OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.OnRewardedAdDisplayedEvent += OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.OnRewardedAdClickedEvent += OnRewardedAdClickedEvent;
        MaxSdkCallbacks.OnRewardedAdHiddenEvent += OnRewardedAdDismissedEvent;
        MaxSdkCallbacks.OnRewardedAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;

        // Load the first rewarded ad
        LoadRewardedAd();
    }

    private void LoadRewardedAd()
    {
        MaxSdk.LoadRewardedAd(rewardedId);
    }

    private void OnRewardedAdLoadedEvent(string adUnitId)
    {
        // Rewarded ad is ready to be shown. MaxSdk.IsRewardedAdReady(adUnitId) will now return 'true'

        // Reset retry attempt
        rewardedRetryAttempt = 0;
    }

    private void OnRewardedAdFailedEvent(string adUnitId, int errorCode)
    {
        // Rewarded ad failed to load 
        // We recommend retrying with exponentially higher delays up to a maximum delay (in this case 64 seconds)

        rewardedRetryAttempt++;
        double retryDelay = Math.Pow(2, Math.Min(6, rewardedRetryAttempt));

        Invoke("LoadRewardedAd", (float)retryDelay);
    }

    private void OnRewardedAdFailedToDisplayEvent(string adUnitId, int errorCode)
    {
        // Rewarded ad failed to display. We recommend loading the next ad
        LoadRewardedAd();
    }

    private void OnRewardedAdDisplayedEvent(string adUnitId) { }

    private void OnRewardedAdClickedEvent(string adUnitId) { }

    private void OnRewardedAdDismissedEvent(string adUnitId)
    {
        // Rewarded ad is hidden. Pre-load the next ad
        LoadRewardedAd();
    }

    private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward)
    {
        // Rewarded ad was displayed and user should receive the reward        
    }

    public void ShowRewarded(string parameter)
    {
        if (MaxSdk.IsRewardedAdReady(rewardedId))
        {
            MaxSdk.ShowRewardedAd(rewardedId);

            //AnalyticsManager.Instance.LogEvent("SkinRewarded");        
        }
    }

    ///////////////////////////

    public void RemoveAds()
    {
        NoAds = true;
        //MaxSdk.HideBanner(bannerAdUnitId);
    }

    public void CloseNoAds()
    {
        PlayerPrefs.DeleteKey("NoAds");
        //MaxSdk.ShowBanner(bannerAdUnitId);
    }

    ///////////////////////////

    private void SwitchNoAds(bool isEnabled)
    {
        if (isEnabled)
        {
            RemoveAds();
        }
        else
        {
            if (AppsFlyerObjectScript.Instance.Pro_Version != ProVersionStatus.True)
            {
                CloseNoAds();
            }            
        }
    }
}
