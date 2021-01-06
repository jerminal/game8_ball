using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TapDetector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static UnityEvent m_OnFirstTap = new UnityEvent();

    private Car m_playerCar;
    private bool m_isFirstTapDone;

    private void Start()
    {
        m_playerCar = GameObject.FindGameObjectWithTag("Player").GetComponent<Car>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!m_isFirstTapDone)
        {
            m_isFirstTapDone = true;
            m_OnFirstTap.Invoke();
        }

        m_playerCar.m_isGasON = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        m_playerCar.m_isGasON = false;
    }
}
