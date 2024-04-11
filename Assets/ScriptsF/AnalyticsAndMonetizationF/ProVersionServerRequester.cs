using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ProVersionServerRequester : MonoBehaviour
{
    private void Start()
    {
        // AppsFlyerObjectScript.Instance._OnProVersionCanceled.AddListener(ProVersionCancelRequest);
    }

    private void OnDestroy()
    {
        // AppsFlyerObjectScript.Instance._OnProVersionCanceled.RemoveListener(ProVersionCancelRequest);
    }

    public void ProVersionCancelRequest()
    {
        AnalyticsManagerSc.Instance.LogEvent("pro_sub_cancel");

        StartCoroutine(ProVersionCancelPostRequest("https://a"));
    }

    IEnumerator ProVersionCancelPostRequest(string url)
    {
        WWWForm form = new WWWForm();
        // form.AddField("subscription_id", AppsFlyerObjectScript.Instance.Subscription_Id);

        UnityWebRequest uwr = UnityWebRequest.Post(url, form);
        yield return uwr.SendWebRequest();

        if (uwr.result == UnityWebRequest.Result.ConnectionError)
        {
            Debug.Log("Error While Sending: " + uwr.error);
        }
        else
        {
            Debug.Log("Received: " + uwr.downloadHandler.text);
        }

        uwr.Dispose();
    }
}
