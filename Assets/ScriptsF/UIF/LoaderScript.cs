using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoaderScript : MonoBehaviour
{
    private int _counter;

    void Start()
    {
        // AppsFlyerObjectScript.Instance._OnDataReceived.AddListener(SwitchOff);
        // PurchaserScript.Instance._OnDataReceived.AddListener(SwitchOff);
        
        StartCoroutine(SwitchOffCor());
    }

    private void OnDestroy()
    {
        // AppsFlyerObjectScript.Instance._OnDataReceived.RemoveListener(SwitchOff);
        // PurchaserScript.Instance._OnDataReceived.RemoveListener(SwitchOff);
    }

    private void SwitchOff()
    {
        _counter++;

        if (_counter == 2)
        {
            StartCoroutine(SwitchOffCor());
        }
    }

    private IEnumerator SwitchOffCor()
    {
        yield return new WaitForSeconds(1);

        gameObject.SetActive(false);
    }
}
