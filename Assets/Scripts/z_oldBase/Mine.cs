using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mine : MonoBehaviour
{
    [SerializeField] private float m_timer;
    [SerializeField] private float m_explosionForceInCenter;
    //[SerializeField] private GameObject m_light;//temp
    //[SerializeField] private float m_lightInterval;
    [SerializeField] private GameObject m_explosion;//temp
    [SerializeField] private bool m_carDestruction;
    private bool m_isActive;
    //private float m_currentLightInterval;
    private CircleCollider2D m_circleCollider2D;
    //private FXController m_FXControllerForLight;
    private FXController m_FXControllerForExplosion;

    private void Start()
    {
        //m_light.SetActive(false);
        m_explosion.SetActive(false);

        //m_currentLightInterval = m_lightInterval;

        m_circleCollider2D = GetComponent<CircleCollider2D>();
        //m_FXControllerForLight = GetComponentInChildren<FXController>();
        m_FXControllerForExplosion = GetComponent<FXController>();
    }

    private void Update()
    {
        if (m_isActive && m_timer > 0)
        {
            m_timer -= Time.deltaTime;
            //m_currentLightInterval -= Time.deltaTime;

            //if (m_currentLightInterval <= 0)
            //{
            //    m_light.SetActive(!m_light.activeSelf);
            //    play light
            //    m_currentLightInterval = m_lightInterval;
            //}

            if (m_timer <= 0)
            {
                Explode();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.root.GetComponent<Car>())
        {
            m_isActive = true;

            m_circleCollider2D.enabled = false;
        }        
    }

    private void Explode()
    {
        m_circleCollider2D.enabled = true;

        List<Collider2D> results = new List<Collider2D>();
        m_circleCollider2D.OverlapCollider(new ContactFilter2D(), results);

        Rigidbody2D rigidbody2D;
        Vector2 targetRadius;
        CollapsingObject collapsingObject;

        foreach (var item in results)
        {
            switch (item.tag)
            {
                case "Player":
                    if (m_carDestruction)
                    {
                        item.gameObject.SetActive(false);

                        GameController.Instance.m_OnGameEnd.Invoke(false);//?
                    }
                    break;

                case "Bot":
                    if (m_carDestruction)
                    {
                        item.gameObject.SetActive(false);
                    }
                    break;

                default:
                    break;
            }            

            collapsingObject = item.GetComponent<CollapsingObject>();

            if (collapsingObject)
            {
                collapsingObject.Collapse();
            }

            rigidbody2D = item.GetComponent<Rigidbody2D>();

            if (rigidbody2D)
            {
                if (item.CompareTag("Wheel") && item.transform.parent != null)
                {
                    continue;
                }

                targetRadius = item.transform.position - transform.position;

                rigidbody2D.AddForce(m_explosionForceInCenter * rigidbody2D.mass * targetRadius.normalized /** Mathf.Clamp01(1/(Mathf.Pow(targetRadius.magnitude, 2)))*/,
                    ForceMode2D.Impulse);
            }
        }

        //m_explosion.SetActive(true);
        m_FXControllerForExplosion.PlayFX();

        Destroy(gameObject);
    }
}
