using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodenBlock : MonoBehaviour
{
    [SerializeField] private float m_timer;
    private bool m_isTimerOn;
    private Rigidbody2D m_rigidbody2D;
    private Rigidbody2D[] m_childRigidbody2Ds;
    
    void Start()
    {
        m_rigidbody2D = GetComponent<Rigidbody2D>();
        m_rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

        m_childRigidbody2Ds = GetComponentsInChildren<Rigidbody2D>();
        foreach (var item in m_childRigidbody2Ds)
        {
            item.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        m_isTimerOn = true;
    }

    void Update()
    {
        if (m_isTimerOn)
        {
            m_timer -= Time.deltaTime;

            if (m_timer <= 0)
            {
                GetComponent<CollapsingObject>().Collapse();
            }
        }
    }
}
