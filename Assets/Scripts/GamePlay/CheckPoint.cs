using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CheckPoint : MonoBehaviour
{
    public static UnityEvent m_OnCheckPointEnter = new UnityEvent();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<LevelController>().SetNewCheckPoint(transform);

            transform.GetChild(0).gameObject.SetActive(false);

            GetComponent<FXController>().PlayFX();

            m_OnCheckPointEnter.Invoke();
        }
    }
}
