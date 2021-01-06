using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Finish : MonoBehaviour
{
    private LevelController m_levelController;
    [SerializeField] private ParticleSystem[] m_particleSystems;

    private void Start()
    {
        m_levelController = FindObjectOfType<LevelController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!GameController.Instance.m_isGameEnd && (collision.CompareTag("Player") || collision.CompareTag("Bot")))
        {
            m_levelController.AddToRaceResultList(collision.gameObject);

            if (collision.CompareTag("Player"))
            {
                foreach (var item in m_particleSystems)
                {
                    item.Play();
                }
            }
        }
    }
}
