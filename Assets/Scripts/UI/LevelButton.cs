using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class LevelButton : MonoBehaviour
{
    private Button m_button;
    private int m_buttonNumber;
    private MainMenuManager m_mainMenuManager;

    private void Start()
    {
        m_mainMenuManager = FindObjectOfType<MainMenuManager>();

        m_button = GetComponent<Button>();
        m_buttonNumber = Int32.Parse(GetComponentInChildren<TMP_Text>().text);

        m_button.interactable = m_buttonNumber <= LevelManager.Instance.FrontLevelNumber;

        m_button.onClick.AddListener(SetTargetLevelNumber);
    }

    private void OnDestroy()
    {
        m_button.onClick.RemoveListener(SetTargetLevelNumber);
    }

    private void SetTargetLevelNumber()
    {
        LevelManager.Instance.TargetLevelNumber = m_buttonNumber;

        m_mainMenuManager.SetTargetLevelNumberButton();
    }
}
