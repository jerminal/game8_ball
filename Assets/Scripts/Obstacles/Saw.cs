using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Saw : MonoBehaviour
{
    [SerializeField] private float m_force;    
    private FXController m_FXController;

    private void Start()
    {
        //m_FXController = GetComponent<FXController>();        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Vector3 direction = (collision.collider.transform.position - transform.position).normalized;
            collision.collider.GetComponent<Rigidbody>().AddForce(direction * m_force, ForceMode.Acceleration);
        }
    }    
}
