using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float m_multiplier;
    [SerializeField] private float m_lerpSpeed;
    private CinemachineVirtualCamera m_virtualCamera;
    private Rigidbody2D m_playerRigidbody2D;
    private float m_initialCameraSize;
    private float m_targetCameraSize;

    private void Start()
    {
        m_virtualCamera = GetComponent<CinemachineVirtualCamera>();
        m_initialCameraSize = m_virtualCamera.m_Lens.OrthographicSize;

        var player = GameObject.FindGameObjectWithTag("Player");
        m_virtualCamera.Follow = player.transform;
        m_playerRigidbody2D = player.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        m_targetCameraSize = m_initialCameraSize * (1 + m_playerRigidbody2D.velocity.magnitude * m_multiplier);

        m_virtualCamera.m_Lens.OrthographicSize = Mathf.Lerp(m_virtualCamera.m_Lens.OrthographicSize, m_targetCameraSize, m_lerpSpeed);
    }
}
