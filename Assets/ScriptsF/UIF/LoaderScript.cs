using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoaderScript : MonoBehaviour
{    
    void Start()
    {
        AppsFlyerObjectScript.Instance._OnDataReceived.AddListener(SwitchOff);
    }

    private void OnDestroy()
    {
        AppsFlyerObjectScript.Instance._OnDataReceived.RemoveListener(SwitchOff);
    }

    private void SwitchOff()
    {
        gameObject.SetActive(false);
    }
}
