using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpPlatform : MonoBehaviour
{
    [SerializeField] private float m_force;
    [SerializeField] private Vector2 m_direction;
    private Rigidbody2D m_currentRigidbody2D;
    private FXController m_FXController;

    private void Start()
    {
        m_FXController = GetComponent<FXController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Car>())//
        {
            m_currentRigidbody2D = collision.GetComponent<Rigidbody2D>();
            m_currentRigidbody2D.AddForce(m_force * m_direction * m_currentRigidbody2D.mass, ForceMode2D.Impulse);

            m_FXController.PlayFX();
        }
    }
}
