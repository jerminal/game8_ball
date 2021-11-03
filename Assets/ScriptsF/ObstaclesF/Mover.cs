using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Mover : MonoBehaviour
{
    [SerializeField] private Axis m_axis;
    [SerializeField] private bool m_directionSwitcher;
    [SerializeField] private float m_distance;
    [SerializeField] private float m_speed;
    [SerializeField] private AnimationCurve m_speedCurve;
    private Vector3 m_motionAxis;
    private Vector3 m_finishPosition;

    void Start()
    {
        switch (m_axis)
        {
            case Axis.X:
                m_motionAxis = transform.right;
                break;
            case Axis.Y:
                m_motionAxis = transform.up;
                break;
            case Axis.Z:
                m_motionAxis = transform.forward;
                break;
            default:
                break;
        }
        
        m_finishPosition = transform.position + m_motionAxis * (m_directionSwitcher ? 1 : -1) * m_distance;        

        transform.DOMove(m_finishPosition, m_distance / m_speed).SetEase(m_speedCurve).SetLoops(-1, LoopType.Yoyo);
    }
}
