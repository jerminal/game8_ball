using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BotTypes
{
    NonEnergetic = 0,
    Energetic = 1,
    Balanced = 2
}

public class Bot : MonoBehaviour
{
    private Car m_car;
    public BotTypes m_botType;

    [Range(-1f, 1f)]
    [SerializeField] private float m_maxDeviationFromVertical;
    private float m_currentDeviationFromVertical;
    private float m_currentDeviationFromHorizontal;
    [SerializeField] private float m_maxInactionTime;
    private float m_timer;
    private Rigidbody2D m_rigidbody2D;
    [SerializeField] private float m_maxInactionSpeed;

    private void Start()
    {
        m_car = GetComponent<Car>();
        m_rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void Update()//NOT FixedUpdate - for override in LateUpdate!
    {
        if (GameController.Instance.m_isGameEnd)
        {
            return;
        }

        m_currentDeviationFromVertical = Vector2.Dot(Vector2.up, transform.up);
        m_currentDeviationFromHorizontal = Vector2.Dot(Vector2.right, transform.up);

        switch (m_botType)
        {
            case BotTypes.NonEnergetic:
                m_car.m_isGasON = m_car.CheckContactDriveWheelWithGround()
                    || (!m_car.CheckContactDriveWheelWithGround() && m_currentDeviationFromVertical < 0.5f);//
                break;

            case BotTypes.Energetic:
                m_car.m_isGasON = true;
                break;

            case BotTypes.Balanced:
                m_car.m_isGasON = m_car.CheckContactDriveWheelWithGround()
                    || (!m_car.CheckContactDriveWheelWithGround() && m_currentDeviationFromVertical < m_maxDeviationFromVertical
                        && m_currentDeviationFromHorizontal > 0);
                break;

            default:
                break;
        }
    }

    private void LateUpdate()
    {
        if (GameController.Instance.m_isGameEnd)
        {
            return;
        }

        if (m_rigidbody2D.linearVelocity.magnitude < m_maxInactionSpeed)
        {
            m_timer += Time.deltaTime;

            if (m_timer > m_maxInactionTime)
            {
                m_car.m_isGasON = true;
            }
        }
        else
        {
            m_timer = 0;
        }
    }
}
