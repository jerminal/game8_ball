using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Finish : MonoBehaviour
{    
    [SerializeField] private ParticleSystem[] m_particleSystems;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameController.Instance.m_OnGameEnd.Invoke(true);
        }

        //foreach (var item in m_particleSystems)
        //{
        //    item.Play();
        //}
    }
}
