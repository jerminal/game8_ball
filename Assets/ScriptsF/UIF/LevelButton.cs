using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private GameObject[] m_stars;
    private Button m_button;
    private int m_buttonNumber;
    private MainMenuManagerSc m_mainMenuManager;

    private void Start()
    {
        m_mainMenuManager = FindObjectOfType<MainMenuManagerSc>();

        m_button = GetComponent<Button>();
        m_buttonNumber = Int32.Parse(GetComponentInChildren<TMP_Text>().text);

        m_button.interactable = m_buttonNumber <= LevelManagerSc.Instance.FrontLevelNumber;

        SetStars();

        m_button.onClick.AddListener(SetTargetLevelNumber);
    }

    private void OnDestroy()
    {
        m_button.onClick.RemoveListener(SetTargetLevelNumber);
    }

    private void SetTargetLevelNumber()//
    {
        LevelManagerSc.Instance.TargetLevelNumber = m_buttonNumber;
        LevelManagerSc.Instance.LoadTargetLevel();

        //m_mainMenuManager.SetTargetLevelNumberButton();
    }

    private void SetStars()
    {
        if (!PlayerPrefs.HasKey("Level" + m_buttonNumber))
        {
            return;
        }
        else
        {
            for (int i = 0; i < m_stars.Length; i++)
            {
                m_stars[i].SetActive(i < PlayerPrefs.GetInt("Level" + m_buttonNumber));
            }
        }
    }
}
