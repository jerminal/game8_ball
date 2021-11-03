using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject m_lossScreen;
    [SerializeField] private GameObject m_winScreen;
    [SerializeField] private GameObject m_pauseScreen;
    
    [SerializeField] private GameObject m_tapArea;//

    [SerializeField] private TMP_Text m_currencyCounterText;
    [SerializeField] private TMP_Text m_levelCompletedText;
    [SerializeField] private TMP_Text m_rewardedText;//

    [SerializeField] private GameObject[] m_stars;

    [SerializeField] private GameObject m_infoCheckPoint;
    [SerializeField] private GameObject m_tutorial;

    private LevelController m_levelController;

    private WaitForSeconds m_delay = new WaitForSeconds(2);

    //public static UnityEvent m_OnHelpButtonClick = new UnityEvent();
    
    private void Start()
    {
        m_levelController = FindObjectOfType<LevelController>();

        SetCurrencyCounter(WalletSc.Currency);

        WalletSc.m_OnCurrencyCountChange.AddListener(SetCurrencyCounter);
        GameController.Instance.m_OnGameEnd.AddListener(ShowEndOfGame);
        CheckPoint.m_OnCheckPointEnter.AddListener(SetInfoCheckPoint);
    }

    private void OnDestroy()
    {
        WalletSc.m_OnCurrencyCountChange.RemoveListener(SetCurrencyCounter);
        GameController.Instance.m_OnGameEnd.RemoveListener(ShowEndOfGame);
        CheckPoint.m_OnCheckPointEnter.RemoveListener(SetInfoCheckPoint);
    }

    private void ShowEndOfGame(bool isWin)
    {
        //m_tapArea.SetActive(false);

        if (isWin)
        {
            SetLevelCompletedText();
            SetStars();
            //SetRewardText();

            m_winScreen.SetActive(true);
        }
        else
        {
            m_lossScreen.SetActive(true);
        }
    }

    private void SetCurrencyCounter(int countOfCurrency)
    {
        m_currencyCounterText.text = countOfCurrency.ToString() + "/" + m_levelController.LevelCountOfCoins.ToString();
    }

    private void SetLevelCompletedText()
    {
        m_levelCompletedText.text = "LEVEL " + LevelManagerSc.Instance.GetCurrentLevelNumber() + " COMPLETED";
    }

    //private void SetRewardText()
    //{
    //    m_rewardedText.text = "REWARD: " + m_levelController.CalculateReward().ToString();
    //}

    //public void StartGameplay()
    //{
    //    m_startBtn.gameObject.SetActive(false);
    //    m_tapArea.SetActive(true);

    //    m_startGameMenu.SetActive(false);
        
    //    GameController.Instance.StartGameplay();
    //}

    public void RestartLevelButton()//
    {
        //GameController.Instance.SetPause(false);

        //LevelManager.Instance.RestartCurrentLevel();

        m_pauseScreen.SetActive(false);
        m_lossScreen.SetActive(false);
        m_winScreen.SetActive(false);

        GameController.Instance.ContinueGameplayAfterLosing();
    }

    public void LoadMainMenuButton()
    {
        GameController.Instance.SetPause(false);

        LevelManagerSc.Instance.LoadMainMenu();
    }

    public void NextLevelButton()
    {
        GameController.Instance.SetPause(false);

        LevelManagerSc.Instance.LoadTargetLevel();
    }

    public void PauseButton()
    {
        GameController.Instance.SetPause(true);

        m_pauseScreen.SetActive(true);
    }

    public void ResumeButton()
    {
        GameController.Instance.SetPause(false);

        m_pauseScreen.SetActive(false);
    }

    private void SetStars()
    {
        int countOfStars = m_levelController.CalculateCountOfStars();

        for (int i = 0; i < m_stars.Length; i++)
        {
            m_stars[i].SetActive(i < countOfStars);
        }
    }

    //public void HelpButton()//temp
    //{
    //    m_OnHelpButtonClick.Invoke();
    //}

    public void ReloadTemp()//temp
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void SetInfoCheckPoint()
    {
        StartCoroutine(ShowInfoCheckPoint());
    }

    private IEnumerator ShowInfoCheckPoint()
    {
        m_infoCheckPoint.SetActive(true);

        yield return m_delay;

        m_infoCheckPoint.SetActive(false);
    }

    public void ShowTutorial()
    {
        m_tutorial.SetActive(true);
    }
}
