using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollapsingObject : MonoBehaviour
{
    [SerializeField] private bool m_isDestroyedAfterCollapse;
    [SerializeField] private float m_destroyTime;
    private List<Rigidbody2D> m_rigidbody2Ds;

    private void Start()
    {
        m_rigidbody2Ds = new List<Rigidbody2D>();

        if (GetComponent<Rigidbody2D>())
        {
            m_rigidbody2Ds.Add(GetComponent<Rigidbody2D>());
        }

        foreach (Transform item in transform)
        {
            if (item.GetComponent<Rigidbody2D>())
            {
                m_rigidbody2Ds.Add(item.GetComponent<Rigidbody2D>());
            }
        }        
    }

    public void Collapse()
    {
        foreach (var item in m_rigidbody2Ds)
        {
            //item.transform.SetParent(null);
            item.bodyType = RigidbodyType2D.Dynamic;

            if (m_isDestroyedAfterCollapse)
            {
                Destroy(item.gameObject, m_destroyTime);
            }
        }        
    }
}
