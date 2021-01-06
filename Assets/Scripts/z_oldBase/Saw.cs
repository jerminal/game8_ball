using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Saw : MonoBehaviour
{
    [SerializeField] private float m_damagePerSecond;
    [SerializeField] private Transform m_sprite;
    [SerializeField] private float m_spriteRotationSpeed;
    private Rigidbody2D m_rigidbody2D;
    private CircleCollider2D m_circleTrigger2D;
    private FXController m_FXController;

    private void Start()
    {
        m_rigidbody2D = GetComponent<Rigidbody2D>();
        m_rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

        m_FXController = GetComponent<FXController>();

        foreach (var item in GetComponents<CircleCollider2D>())
        {
            if (item.isTrigger)
            {
                m_circleTrigger2D = item;
                break;
            }
        }
    }

    private void Update()
    {
        m_sprite.Rotate(0, 0, m_spriteRotationSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Tire"))
        {
            collision.collider.gameObject.SetActive(false);
        }

        TryDetectWheel(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDetectWheel(collision);
    }

    private void TryDetectWheel(Collision2D collision)
    {
        if (collision.collider.CompareTag("Wheel"))
        {
            collision.collider.GetComponent<Wheel>().Damage(m_damagePerSecond * Time.deltaTime);//!?!?!?!?!?

            foreach (var item in collision.contacts)
            {
                m_FXController.PlayFX(item.point);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wheel"))//
        {
            Activate();

            m_circleTrigger2D.enabled = false;
        }
    }

    private void Activate()
    {
        m_rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
    }
}
