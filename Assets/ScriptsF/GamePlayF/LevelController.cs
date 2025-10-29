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

    private WaitForSeconds m_delay;

    private float m_defaultCameraRotation;

    //private int m_attemptCounter;

    private int AttemptCounter
    {
        get
        {
            return PlayerPrefs.GetInt("AttemptCounter", 0);
        }
        set
        {
            PlayerPrefs.SetInt("AttemptCounter", value);
        }
    }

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
        m_currentCheckPoint = m_startPoint;

        InstantiatePlayer();

        m_levelCountOfCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        WalletSc.Currency = 0;
    }

    void Start()
    {
        m_playerRigidbody = m_player.GetComponent<Rigidbody>();                

        m_virtualCamera = FindObjectOfType<CinemachineVirtualCamera>();
        m_cinemachineOrbitalTransposer = m_virtualCamera.GetCinemachineComponent<CinemachineOrbitalTransposer>();

        m_delay = new WaitForSeconds(0.1f);

        m_defaultCameraRotation = m_currentCheckPoint.rotation.eulerAngles.y;

        AnalyticsManagerSc.Instance.LogEventWithPropertyInt("LevelStart", "Number", LevelManagerSc.Instance.GetCurrentLevelNumber());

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
        m_player = Instantiate(m_playerPrefab, m_currentCheckPoint.position, m_currentCheckPoint.rotation);
    }

    public void SetNewCheckPoint(Transform transform)
    {
        m_currentCheckPoint = transform;
    }

    private void SetPlayerPositionInCheckPoint()
    {
        AttemptCounter++;
        
        // if (LevelManagerSc.Instance.GetCurrentLevelNumber() != 1 && AttemptCounter > 2)
        // {
        //     ApplovinManager.Instance.ShowInterstitial();
        // }

        m_player.transform.position = m_currentCheckPoint.position;
        m_player.transform.rotation = m_currentCheckPoint.rotation;

        m_playerRigidbody.linearVelocity = Vector3.zero;
        m_playerRigidbody.angularVelocity = Vector3.zero;

        StartCoroutine(SetXAxis());        
    }

    private void CompleteLevel(bool isWin)
    {
        if (isWin)
        {
            LevelManagerSc.Instance.m_OnLevelCompleted.Invoke();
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

        if (!PlayerPrefs.HasKey("Level" + LevelManagerSc.Instance.GetCurrentLevelNumber()))
        {
            PlayerPrefs.SetInt("Level" + LevelManagerSc.Instance.GetCurrentLevelNumber(), countOfStars);            
        }

        return countOfStars;
    }

    private IEnumerator SetXAxis()
    {
        float additionalRotation = m_currentCheckPoint.rotation.eulerAngles.y - m_defaultCameraRotation;

        for (int i = 0; i < 10; i++)
        {
            yield return m_delay;

            m_cinemachineOrbitalTransposer.m_XAxis.Value = additionalRotation;
        }
    }
}
