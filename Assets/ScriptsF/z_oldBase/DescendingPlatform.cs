using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DescendingPlatform : MonoBehaviour
{
    private Rigidbody2D m_rigidbody2D;

    void Start()
    {
        m_rigidbody2D = GetComponent<Rigidbody2D>();
        m_rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        m_rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        m_rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        m_rigidbody2D.linearVelocity = Vector2.zero;
    }
}
