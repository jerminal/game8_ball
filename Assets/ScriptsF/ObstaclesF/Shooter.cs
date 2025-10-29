using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] private GameObject m_bullet;
    [SerializeField] private float m_timeInterval;
    [SerializeField] private float m_bulletSpeed;
    private float m_timer;
    private GameObject m_currentBullet;
        
    void Update()
    {
        m_timer += Time.deltaTime;

        if (m_timer > m_timeInterval)
        {
            m_timer = 0;

            m_currentBullet = Instantiate(m_bullet, transform.position, transform.rotation);
            m_currentBullet.GetComponent<Rigidbody>().linearVelocity = m_currentBullet.transform.forward * m_bulletSpeed;
            Destroy(m_currentBullet, 10);
        }
    }
}
