using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJoystick : MonoBehaviour
{
    [SerializeField] private float m_forceMultiplier;
    [SerializeField] private DynamicJoystick m_dynamicJoystick;
    private Rigidbody m_rb;

    private void Start()
    {
        m_rb = GetComponent<Rigidbody>();
    }

    public void FixedUpdate()
    {
        //to do: control rotation with camera rotation
        Vector3 direction = Vector3.forward * m_dynamicJoystick.Vertical + Vector3.right * m_dynamicJoystick.Horizontal;
        m_rb.AddForce(direction * m_forceMultiplier * Time.fixedDeltaTime, ForceMode.Acceleration);
    }
}
