using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using TMPro;
using UnityEngine.UI;

public class LevelController : MonoBehaviour
{
    [SerializeField] private Garage m_garage;
    private GameObject[] m_startPoints;
    [SerializeField] private GameObject[] m_teleportPoints;
    private GameObject m_player;
    private List<GameObject> m_bots;    
    private int m_playerIndexInStartPoints;
    [SerializeField] private float m_checkBotsTimeInterval;
    private float m_checkBotsTimer;
    [SerializeField] private float m_botLagMaxDistance;
    [SerializeField] private float m_botAheadMaxDistance;
    private List<GameObject> m_checkBotsResult;
    private int m_leftNearestTeleportPoint;
    private int m_rightNearestTeleportPoint;
    private CinemachineVirtualCamera m_virtualCamera;
    [SerializeField] private float m_additionalStock;
    [SerializeField] private float m_botStartDelay;
    [SerializeField] private float m_shareOfBotsForDelay;
    private List<GameObject> m_raceResultList;
    [SerializeField] private float m_rewardMultiplier;
    [SerializeField] private float m_timeBufferAfterPlayerFinish;

    private void OnEnable()
    {
        m_bots = new List<GameObject>();

        InstantiatePlayer();
        InstantiateBots(m_garage.GetTotalCountOfCars() - 1);
    }

    void Start()
    {
        m_startPoints = GameObject.FindGameObjectsWithTag("StartPoint");

        SetPlayerStartPosition();
        SetBotsStartPosition();

        m_checkBotsResult = new List<GameObject>();

        m_virtualCamera = FindObjectOfType<CinemachineVirtualCamera>();

        m_raceResultList = new List<GameObject>();

        TapDetector.m_OnFirstTap.AddListener(StartBots);

        AnalyticsManager.Instance.LogEventWithPropertyInt("LevelStart", "Number", LevelManager.Instance.GetCurrentLevelNumber());
    }

    private void OnDestroy()
    {
        TapDetector.m_OnFirstTap.RemoveListener(StartBots);
    }

    private void InstantiatePlayer()
    {
        m_player = Instantiate(m_garage.GetPlayerCarItem().m_prefab);
        m_player.tag = "Player";

        foreach (var item in m_player.GetComponentsInChildren<SpriteRenderer>())
        {
            item.sortingLayerName = "Player";
            //item.sortingOrder = -1;

            if (item.CompareTag("Outline"))
            {
                item.enabled = true;
            }
        }
        SpriteRenderer spriteRenderer = m_player.GetComponent<SpriteRenderer>();
        spriteRenderer.sortingLayerName = "Player";
        //spriteRenderer.sortingOrder = 0;

        m_player.GetComponentInChildren<Canvas>().sortingLayerName = "Player";
        m_player.GetComponentInChildren<Image>().enabled = true;
        m_player.GetComponentInChildren<TMP_Text>().text = MainMenuManager.PlayerName;
    }

    private void InstantiateBots(int count)
    {
        CarItem[] carItems = m_garage.GetBotCarItemsArray(count, true);

        Array values = Enum.GetValues(typeof(BotTypes));
        
        for (int i = 0; i < carItems.Length; i++)
        {
            m_bots.Add(Instantiate(carItems[i].m_prefab));
            m_bots[m_bots.Count - 1].GetComponent<Bot>().m_botType = (BotTypes)values.GetValue(UnityEngine.Random.Range(0, values.Length));
            m_bots[m_bots.Count - 1].tag = "Bot";
        }        
    }

    private void SetPlayerStartPosition()
    {
        m_playerIndexInStartPoints = UnityEngine.Random.Range(0, m_startPoints.Length);

        m_player.transform.position = m_startPoints[m_playerIndexInStartPoints].transform.position;
    }

    private void SetBotsStartPosition()
    {
        for (int i = 0; i < m_bots.Count; i++)
        {
            m_bots[i].transform.position = m_startPoints
                [(int)Mathf.Repeat(i != m_playerIndexInStartPoints ? i : (m_startPoints.Length - 1), m_startPoints.Length)].transform.position;//!
        }
    }

    private void Update()
    {
        m_checkBotsTimer += Time.deltaTime;

        if (m_checkBotsTimer > m_checkBotsTimeInterval)
        {
            m_checkBotsTimer = 0;

            CheckBots();

            if (m_checkBotsResult.Count > 0)
            {
                foreach (var item in m_checkBotsResult)
                {
                    DetermineNearestTeleportPointsToPlayer();
                    
                    TryTeleportBot(item);
                }

                m_checkBotsResult.Clear();
            }
        }
    }

    private void CheckBots()
    {
        float xDistance;

        foreach (var item in m_bots)
        {
            xDistance = m_player.transform.position.x - item.transform.position.x;

            if (xDistance > m_botLagMaxDistance || (- xDistance) > m_botAheadMaxDistance)
            {
                m_checkBotsResult.Add(item);
            }
        }
    }

    private void DetermineNearestTeleportPointsToPlayer()
    {
        for (int i = 0; i < m_teleportPoints.Length; i++)
        {
            if (m_teleportPoints[i].transform.position.x > m_player.transform.position.x)
            {
                m_rightNearestTeleportPoint = i;
                m_leftNearestTeleportPoint = Mathf.Clamp(i - 1, 0, m_teleportPoints.Length - 1);
                return;
            }            
        }

        m_rightNearestTeleportPoint = m_teleportPoints.Length - 1;
        m_leftNearestTeleportPoint = m_teleportPoints.Length - 1;
    }

    private void TryTeleportBot(GameObject bot)
    {
        if (bot.transform.position.x < m_player.transform.position.x)
        {
            for (int i = m_leftNearestTeleportPoint; i >= 0; i--)
            {
                if (m_teleportPoints[i].transform.position.x
                    < (m_virtualCamera.transform.position.x - m_virtualCamera.m_Lens.OrthographicSize * m_virtualCamera.m_Lens.Aspect - m_additionalStock))
                {
                    bot.transform.position = m_teleportPoints[i].transform.position;
                    break;
                }
            }
        }
        else
        {
            for (int i = m_rightNearestTeleportPoint; i < m_teleportPoints.Length; i++)
            {
                if (m_teleportPoints[i].transform.position.x
                    > (m_virtualCamera.transform.position.x + m_virtualCamera.m_Lens.OrthographicSize * m_virtualCamera.m_Lens.Aspect + m_additionalStock))
                {
                    bot.transform.position = m_teleportPoints[i].transform.position;
                    break;
                }
            }
        }

        bot.transform.rotation = Quaternion.identity;
    }

    private void StartBots()
    {
        List<Bot> bots = new List<Bot>();

        foreach (var item in m_bots)
        {
            bots.Add(item.GetComponent<Bot>());

            if (UnityEngine.Random.Range(0, 1f) > m_shareOfBotsForDelay)
            {
                bots[bots.Count - 1].enabled = true;
            }
        }        

        StartCoroutine(StartBotsAfterDelay(bots));
    }

    private IEnumerator StartBotsAfterDelay(List<Bot> bots)
    {
        yield return new WaitForSeconds(m_botStartDelay);

        foreach (var item in bots)
        {
            item.enabled = true;
        }
    }

    public void AddToRaceResultList(GameObject gameObject)
    {
        m_raceResultList.Add(gameObject);

        if (gameObject.CompareTag("Player"))
        {
            StartCoroutine(RaceEnd());            
        }        
    }

    private IEnumerator RaceEnd()
    {
        yield return new WaitForSeconds(m_timeBufferAfterPlayerFinish);

        GameController.Instance.m_OnGameEnd.Invoke(true);
        LevelManager.Instance.m_OnLevelCompleted.Invoke();
        Wallet.ChangeCurrencyCount(CalculateReward());
        FillRaceResultList();
    }

    public int CalculateReward()
    {
        return (int)Math.Round(m_rewardMultiplier / (m_raceResultList.IndexOf(m_player) + 1), 0, MidpointRounding.AwayFromZero);
    }

    private void FillRaceResultList()
    {
        List<GameObject> botsBeforeFinish = new List<GameObject>();

        foreach (var item in m_bots)
        {
            if (!m_raceResultList.Contains(item))
            {
                botsBeforeFinish.Add(item);                
            }
        }

        m_raceResultList.AddRange(botsBeforeFinish);        
    }
}
