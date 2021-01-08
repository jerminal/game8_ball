using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJoystick : MonoBehaviour
{
    [SerializeField] private float m_forceMultiplier;
    [SerializeField] private FloatingJoystick m_floatingJoystick;
    private Rigidbody m_rb;

    private void Start()
    {
        m_rb = GetComponent<Rigidbody>();
    }

    public void FixedUpdate()
    {
        Vector3 direction = Vector3.forward * m_floatingJoystick.Vertical + Vector3.right * m_floatingJoystick.Horizontal;
        m_rb.AddForce(direction * m_forceMultiplier * Time.fixedDeltaTime, ForceMode.Acceleration);
    }
}
