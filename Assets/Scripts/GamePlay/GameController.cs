using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameEvent : UnityEvent<bool> { }

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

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
    }

    [NonSerialized] public bool m_isPauseOn;
    [NonSerialized] public bool m_isGameEnd;

    public bool FirstStart
    {
        get
        {
            return !PlayerPrefs.HasKey("FirstStart");
        }
        set
        {
            PlayerPrefs.SetInt("FirstStart", 1);
        }
    }

    //public static UnityEvent m_OnStartGameplay = new UnityEvent();
    public UnityEvent m_OnContinueGameplayAfterLosing = new UnityEvent();
    public GameEvent m_OnGameEnd = new GameEvent();
    //public UnityEvent m_OnFirstStart = new UnityEvent();

    void Start()
    {
        //PlayerPrefs.DeleteAll();

        if (FirstStart)
        {
            FirstStart = true;
            //AnalyticsManager.Instance.LogEvent("AppInstall");
            FindObjectOfType<UIManager>().ShowTutorial();
        }

        m_OnGameEnd.AddListener(SetEndOfGame);
    }

    private void OnDestroy()
    {
        m_OnGameEnd.RemoveListener(SetEndOfGame);
    }

    //public void StartGameplay()
    //{
    //    m_OnStartGameplay.Invoke();
    //}

    public void ContinueGameplayAfterLosing()
    {
        SetPause(false);
        m_isGameEnd = false;

        m_OnContinueGameplayAfterLosing.Invoke();
    }

    public void SetPause(bool isPauseOn)
    {
        m_isPauseOn = isPauseOn;

        if (isPauseOn)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }

    private void SetEndOfGame(bool isWin)
    {
        if (m_isGameEnd)
        {
            return;
        }

        SetPause(true);
        m_isGameEnd = true;
    }
}
