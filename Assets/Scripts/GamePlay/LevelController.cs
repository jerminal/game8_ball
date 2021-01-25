using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using TMPro;
using UnityEngine.UI;

public class LevelController : MonoBehaviour
{
    //[SerializeField] private Garage m_garage;
    [SerializeField] private GameObject m_playerPrefab;
    private GameObject m_player;
    private Transform m_startPoint;
    private Transform m_currentCheckPoint;
    private int m_levelCountOfCoins;
    private int m_counterOfCollectedCoins;
    private Rigidbody m_playerRigidbody;

    private CinemachineVirtualCamera m_virtualCamera;
    private CinemachineOrbitalTransposer m_cinemachineOrbitalTransposer;

    public int LevelCountOfCoins
    {
        get
        {
            return m_levelCountOfCoins;
        }
        set
        {
            m_levelCountOfCoins = value;
        }
    }

    public int CounterOfCollectedCoins
    {
        get
        {
            return m_counterOfCollectedCoins;
        }
        set
        {
            m_counterOfCollectedCoins = value;
        }
    }
    
    private void OnEnable()
    {
        m_startPoint = GameObject.FindGameObjectWithTag("StartPoint").transform;

        InstantiatePlayer();

        m_levelCountOfCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        Wallet.Currency = 0;
    }

    void Start()
    {
        m_playerRigidbody = m_player.GetComponent<Rigidbody>();
        
        m_currentCheckPoint = m_startPoint;        

        m_virtualCamera = FindObjectOfType<CinemachineVirtualCamera>();
        m_cinemachineOrbitalTransposer = m_virtualCamera.GetCinemachineComponent<CinemachineOrbitalTransposer>();

        //AnalyticsManager.Instance.LogEventWithPropertyInt("LevelStart", "Number", LevelManager.Instance.GetCurrentLevelNumber());

        GameController.Instance.m_OnContinueGameplayAfterLosing.AddListener(SetPlayerPositionInCheckPoint);
        GameController.Instance.m_OnGameEnd.AddListener(CompleteLevel);
    }

    private void OnDestroy()
    {
        GameController.Instance.m_OnContinueGameplayAfterLosing.RemoveListener(SetPlayerPositionInCheckPoint);
        GameController.Instance.m_OnGameEnd.RemoveListener(CompleteLevel);
    }

    private void InstantiatePlayer()
    {
        //m_player = Instantiate(m_garage.GetPlayerCarItem().m_prefab);
        m_player = Instantiate(m_playerPrefab, m_startPoint.position, m_startPoint.rotation);
    }

    public void SetNewCheckPoint(Transform transform)
    {
        m_currentCheckPoint = transform;
    }

    private void SetPlayerPositionInCheckPoint()
    {
        m_player.transform.position = m_currentCheckPoint.position;
        //m_player.transform.rotation = m_currentCheckPoint.rotation;

        m_playerRigidbody.velocity = Vector3.zero;

        m_cinemachineOrbitalTransposer.m_XAxis.Value = m_currentCheckPoint.rotation.eulerAngles.y;
    }    

    private void CompleteLevel(bool isWin)
    {
        if (isWin)
        {
            LevelManager.Instance.m_OnLevelCompleted.Invoke();
            //CalculateCountOfStars();
            //add level coins to wallet?
        }        
    }

    public int CalculateCountOfStars()
    {
        float shareOfCollectedCoins = (float)m_counterOfCollectedCoins / (float)m_levelCountOfCoins;
        int countOfStars;

        if (shareOfCollectedCoins < 0.5f)
        {
            countOfStars = 1;
        }
        else if (shareOfCollectedCoins >= 0.5f && shareOfCollectedCoins < 0.75f)
        {
            countOfStars = 2;
        }
        else
        {
            countOfStars = 3;
        }

        if (!PlayerPrefs.HasKey("Level" + LevelManager.Instance.GetCurrentLevelNumber()))
        {
            PlayerPrefs.SetInt("Level" + LevelManager.Instance.GetCurrentLevelNumber(), countOfStars);            
        }

        return countOfStars;
    }
}
