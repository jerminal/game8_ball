using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VelocityBooster : MonoBehaviour
{
    [SerializeField] private float m_force;
    [SerializeField] private float m_actionDistance;
    [SerializeField] private float m_actionStartDistance;
    [SerializeField] private Transform m_startPoint;
    private List<Rigidbody2D> m_incomingRigidbody2Ds;
    private Rigidbody2D m_currentRigidbody2D;

    void Start()
    {
        m_incomingRigidbody2Ds = new List<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.transform.root.position - m_startPoint.position).magnitude < m_actionStartDistance)
        {
            m_currentRigidbody2D = collision.transform.root.GetComponent<Rigidbody2D>();

            if (!m_incomingRigidbody2Ds.Contains(m_currentRigidbody2D))
            {
                m_incomingRigidbody2Ds.Add(m_currentRigidbody2D);
            }            
        }
    }

    private void FixedUpdate()
    {
        foreach (var item in m_incomingRigidbody2Ds)
        {
            if ((item.transform.position - m_startPoint.position).magnitude < m_actionDistance)
            {
                
                item.AddForce(m_force * transform.up * Time.fixedDeltaTime * item.mass, ForceMode2D.Force);
            }
            else
            {
                m_incomingRigidbody2Ds.Remove(item);
                break;
            }
        }
    }
}
