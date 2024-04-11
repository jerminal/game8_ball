using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class LevelManagerSc : MonoBehaviour
{
    /// <summary>
    /// /////////////
    /// </summary>

    public static LevelManagerSc Instance { get; private set; }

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

    public int m_availableLevelsCount;
    //private int m_targetLevelNumber;

    public int FrontLevelNumber
    {
        get
        {
            return PlayerPrefs.GetInt("FrontLevelNumber", 1);
        }
        set
        {
            if (value > PlayerPrefs.GetInt("FrontLevelNumber", 1))
            {
                PlayerPrefs.SetInt("FrontLevelNumber", value);

                //AnalyticsManager.Instance.LogEventWithPropertyInt("LevelComplete", "Order", value - 1);//an

                //if (value == 4)//after 3 tutorial
                //{
                //    AnalyticsManager.Instance.LogEvent("TutorialDone");
                //}
            }
        }
    }

    public int TargetLevelNumber
    {
        get
        {
            return PlayerPrefs.GetInt("TargetLevelNumber", 1);
        }
        set
        {
            PlayerPrefs.SetInt("TargetLevelNumber", value);
        }
    }

    public UnityEvent m_OnLevelCompleted = new UnityEvent();



    private void Start()
    {
        m_OnLevelCompleted.AddListener(OnLevelCompleted);
        // AppsFlyerObjectScript.Instance._OnProVersionPurchased.AddListener(OpenAllLevels);
        // AppsFlyerObjectScript.Instance._OnProVersionCanceled.AddListener(CloseLevels);
        // PurchaserScript.Instance.subscriptionAvailability.AddListener(SwitchLevelsAvailability);
    }

    private void OnDestroy()
    {
        m_OnLevelCompleted.RemoveListener(OnLevelCompleted);
        // AppsFlyerObjectScript.Instance._OnProVersionPurchased.RemoveListener(OpenAllLevels);
        // AppsFlyerObjectScript.Instance._OnProVersionCanceled.RemoveListener(CloseLevels);
        // PurchaserScript.Instance.subscriptionAvailability.RemoveListener(SwitchLevelsAvailability);
    }

    public int GetCurrentLevelNumber()
    {
        return Int32.Parse(SceneManager.GetActiveScene().name.Substring(6));
    }

    private IEnumerator LoadScene(string name, bool isAsync)
    {
        if (!isAsync)
        {
            SceneManager.LoadScene(name);
            yield break;
        }

        var loading = SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive);

        while (!loading.isDone)
        {
            yield return null;
        }

        SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
    }
    
    public void LoadMainMenu()
    {
        StartCoroutine(LoadScene("_MainMenu", false));
    }

    public void RestartCurrentLevel()
    {
        StartCoroutine(LoadScene(SceneManager.GetActiveScene().name, false));
    }

    public void OnLevelCompleted()
    {
        int currentLevelNumber = GetCurrentLevelNumber();

        if (currentLevelNumber < m_availableLevelsCount)
        {
            TargetLevelNumber = currentLevelNumber + 1;

            if (TargetLevelNumber > FrontLevelNumber)
            {
                FrontLevelNumber = TargetLevelNumber;
            }            
        }
        else
        {
            int randomLevelNumber = UnityEngine.Random.Range(1, m_availableLevelsCount);
            TargetLevelNumber = randomLevelNumber;
        }
    }

    public void LoadTargetLevel()
    {
        //if (TargetLevelNumber == 0)
        //{
        //    TargetLevelNumber = FrontLevelNumber;
        //}

        StartCoroutine(LoadScene("_Level" + TargetLevelNumber, false));
    }

    private void OpenAllLevels()
    {
        FrontLevelNumber = m_availableLevelsCount;
    }

    private void CloseLevels()
    {
        FrontLevelNumber = TargetLevelNumber;
    }

    private void SwitchLevelsAvailability(bool isEnabled)
    {
        if (isEnabled)
        {
            OpenAllLevels();
        }
        else
        {
            CloseLevels();
        }
    }
}
