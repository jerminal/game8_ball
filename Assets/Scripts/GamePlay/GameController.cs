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

    //public UIManager m_UIManager;//?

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
    //public static UnityEvent m_OnContinueGameplay = new UnityEvent();
    public GameEvent m_OnGameEnd = new GameEvent();

    void Start()
    {
        //m_isGameEnd = false;

        m_OnGameEnd.AddListener(SetEndOfGame);

        if (FirstStart)
        {
            FirstStart = true;
            AnalyticsManager.Instance.LogEvent("AppInstall");
        }
    }

    private void OnDestroy()
    {
        m_OnGameEnd.RemoveListener(SetEndOfGame);
    }

    //public void StartGameplay()
    //{
    //    SetPause(false);

    //    m_OnStartGameplay.Invoke();
    //}

    //public void ContinueGameplay()
    //{
    //    SetPause(false);

    //    m_OnContinueGameplay.Invoke();

    //    m_isGameEnd = false;
    //}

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

        m_isGameEnd = true;

        //SetPause(true);//?
    }    
}
