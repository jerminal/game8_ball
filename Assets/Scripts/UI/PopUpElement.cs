using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PopUpElement : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private float m_timer;
    private float m_currentTime;
        
    private void Update()
    {
        m_currentTime += Time.deltaTime;

        if (m_currentTime > m_timer)
        {
            SwitchOff();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SwitchOff();
    }

    private void SwitchOff()
    {
        m_currentTime = 0;
        gameObject.SetActive(false);
    }
}
