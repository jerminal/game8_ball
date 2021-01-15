using System.Collections;
using System.Collections.Generic;
using UnityEngine;

enum Axis
{
    X,
    Y,
    Z
}

public class Rotator : MonoBehaviour
{
    [SerializeField] private Axis m_axis;
    [SerializeField] private float m_speed;
    [SerializeField] private bool m_directionSwitcher;
    private float m_rotation;

    private void Start()
    {
        m_rotation = (m_directionSwitcher ? 1 : -1) * m_speed * Time.fixedDeltaTime;
    }

    private void FixedUpdate()
    {
        switch (m_axis)
        {
            case Axis.X:
                transform.Rotate(m_rotation, 0, 0);
                break;
            case Axis.Y:
                transform.Rotate(0, m_rotation, 0);
                break;
            case Axis.Z:
                transform.Rotate(0, 0, m_rotation);
                break;
            default:
                break;
        }
    }
}
