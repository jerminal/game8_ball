using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float m_multiplierForCameraReaction;
    private CinemachineVirtualCamera m_virtualCamera;
    private CinemachineOrbitalTransposer m_cinemachineOrbitalTransposer;
    private Transform m_playerTransform;
    private Rigidbody m_playerRigidbody;

    private void Start()
    {
        m_virtualCamera = GetComponent<CinemachineVirtualCamera>();
        m_cinemachineOrbitalTransposer = m_virtualCamera.GetCinemachineComponent<CinemachineOrbitalTransposer>();

        m_playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        m_playerRigidbody = m_playerTransform.GetComponent<Rigidbody>();

        m_virtualCamera.Follow = m_playerTransform;
        m_virtualCamera.LookAt = m_playerTransform;
    }    

    private void FixedUpdate()
    {
        m_cinemachineOrbitalTransposer.m_RecenterToTargetHeading.m_RecenteringTime =
            m_multiplierForCameraReaction / Mathf.Clamp(m_playerRigidbody.linearVelocity.magnitude, 0.00001f, 10f);

        //Debug.Log(m_playerRigidbody.velocity.magnitude);
    }
}
