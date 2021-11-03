using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Prompt : MonoBehaviour
{
    private void Start()
    {
        TapDetector.m_OnFirstTap.AddListener(SwitchOff);
    }

    private void OnDestroy()
    {
        TapDetector.m_OnFirstTap.RemoveListener(SwitchOff);
    }

    private void SwitchOff()
    {
        gameObject.SetActive(false);
    }
}
