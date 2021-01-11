using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJoystick : MonoBehaviour
{
    [SerializeField] private float m_maxForce;
    private DynamicJoystick m_dynamicJoystick;
    private Camera m_camera;
    private Rigidbody m_rb;
    [SerializeField] private AnimationCurve m_forceCurve;

    private void Start()
    {
        m_dynamicJoystick = FindObjectOfType<DynamicJoystick>();
        m_camera = FindObjectOfType<Camera>();
        m_rb = GetComponent<Rigidbody>();        
    }

    public void FixedUpdate()
    {
        Vector3 cameraForwardInHorizontalPlane = Vector3.ProjectOnPlane(m_camera.transform.forward, Vector3.up).normalized;
        Vector3 cameraRightInHorizontalPlane = - Vector3.Cross(cameraForwardInHorizontalPlane, Vector3.up).normalized;

        Vector3 direction = cameraForwardInHorizontalPlane * m_dynamicJoystick.Vertical + cameraRightInHorizontalPlane * m_dynamicJoystick.Horizontal;
        m_rb.AddForce(direction.normalized * m_forceCurve.Evaluate(direction.magnitude) * m_maxForce * Time.fixedDeltaTime, ForceMode.Acceleration);
    }
}
