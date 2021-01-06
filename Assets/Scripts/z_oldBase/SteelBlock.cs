using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteelBlock : MonoBehaviour
{
    private Rigidbody2D m_rigidbody2D;

    private void Start()
    {
        m_rigidbody2D = GetComponent<Rigidbody2D>();
        m_rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Car>())
        {
            m_rigidbody2D.bodyType = RigidbodyType2D.Dynamic;

            GetComponent<CircleCollider2D>().enabled = false;
        }
    }
}
