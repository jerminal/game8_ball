using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bob : MonoBehaviour
{
    [SerializeField] private float m_maxDeflectionAngle;
    [SerializeField] private float m_speed;
    [SerializeField] private AnimationCurve m_speedCurve;
    private float m_currentDeflectionAngle;
    private float m_rotation;

    private bool m_switchFlag;
    private float m_switchTimer;

    private void Start()
    {
        m_rotation = m_speed * Time.fixedDeltaTime;
    }

    private void Update()
    {
        if (m_switchFlag)
        {
            m_switchTimer += Time.deltaTime;

            if (m_switchTimer > 1)
            {
                m_switchTimer = 0;
                m_switchFlag = false;
            }
        }
    }

    private void FixedUpdate()
    {
        m_currentDeflectionAngle = Vector3.Angle(-Vector3.up, transform.forward);

        transform.Rotate(transform.right, m_rotation * (m_speedCurve.Evaluate(m_currentDeflectionAngle / m_maxDeflectionAngle) + 0.05f));//?

        if (m_currentDeflectionAngle > m_maxDeflectionAngle && !m_switchFlag)
        {
            m_rotation = -m_rotation;
            m_switchFlag = true;
        }
    }
}
