using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tire : MonoBehaviour
{
    private ParticleSystem m_particleSystem;

    void Start()
    {
        m_particleSystem = transform.parent.GetComponentInChildren<ParticleSystem>();
    }

    private void OnDisable()
    {
        m_particleSystem.Play();
        //Destroy();
    }
}
