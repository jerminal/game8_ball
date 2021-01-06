using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wheel : MonoBehaviour
{
    [SerializeField] private float m_hp;

    public void Damage(float damage)
    {
        m_hp -= damage;

        if (m_hp <= 0)
        {
            Detach();
        }
    }

    private void Detach()
    {
        WheelJoint2D[] wheelJoint2Ds = GetComponentsInParent<WheelJoint2D>();

        foreach (var item in wheelJoint2Ds)
        {
            if (item.connectedBody.gameObject == gameObject)
            {
                Destroy(item);
                transform.SetParent(null);
                SetSortingLayerForDetachedWheel();
                break;
            }
        }
    }

    public void SetSortingLayerForDetachedWheel()
    {
        foreach (var item in GetComponentsInChildren<SpriteRenderer>())
        {
            item.sortingLayerName = "Bots";
            item.sortingOrder = -5;
        }
    }
}
