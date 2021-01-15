using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private Axis m_axis;
    [SerializeField] private bool m_directionSwitcher;
    [SerializeField] private float m_distance;
    [SerializeField] private float m_speed;
    [SerializeField] private AnimationCurve m_speedCurve;
    private Vector3 m_motionAxis;
    private Vector3 m_startPosition;
    private Vector3 m_finishPosition;
    private Vector3 m_motion;

    private bool m_switchFlag;
    private float m_switchTimer;

    void Start()
    {
        m_startPosition = transform.position;

        switch (m_axis)
        {
            case Axis.X:
                m_motionAxis = Vector3.right;
                break;
            case Axis.Y:
                m_motionAxis = Vector3.up;
                break;
            case Axis.Z:
                m_motionAxis = Vector3.forward;
                break;
            default:
                break;
        }
        
        m_finishPosition = m_startPosition + m_motionAxis * (m_directionSwitcher ? 1 : -1) * m_distance;
        m_motion = m_motionAxis * (m_directionSwitcher ? 1 : -1) * m_speed * Time.fixedDeltaTime;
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
        transform.Translate(m_motion * (m_speedCurve.Evaluate((transform.position - m_startPosition).magnitude / m_distance) + 0.005f));//?

        if (((transform.position - m_startPosition).magnitude > m_distance || (transform.position - m_finishPosition).magnitude > m_distance) && !m_switchFlag)
        {
            m_motion = -m_motion;
            m_switchFlag = true;
        }
    }
}
