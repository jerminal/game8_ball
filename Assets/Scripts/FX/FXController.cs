using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FXController : MonoBehaviour
{
    [SerializeField] private GameObject m_prefab;
    [SerializeField] private Transform m_referentialTransformForFXPosition;
    [SerializeField] private bool m_isFXChildOfThisGameobject;
    [SerializeField] private bool m_destroyAfterWork;
    [SerializeField] private float m_destroyTime;
    private GameObject m_FX;
    private ParticleSystem m_particleSystem;
    private Vector3 m_defaultPosition;

    private void Start()
    {
        if (m_referentialTransformForFXPosition != null)
        {
            m_defaultPosition = m_referentialTransformForFXPosition.position;
        }
        else
        {
            m_defaultPosition = transform.position;
        }
        
        //m_defaultPosition = m_referentialTransformForFXPosition?.position ?? transform.position;
        Transform parent = m_isFXChildOfThisGameobject ? transform : transform.parent;
        m_FX = Instantiate(m_prefab, m_defaultPosition, Quaternion.identity, parent);
        m_particleSystem = m_FX.GetComponent<ParticleSystem>();
    }
    
    private void Play(Vector3 position, Quaternion rotation, Vector3 scale)
    {
        m_FX.transform.position = position;
        m_FX.transform.rotation = rotation;
        m_FX.transform.localScale = scale;

        m_particleSystem.Play();

        if (m_destroyAfterWork)
        {
            Destroy(m_FX, m_destroyTime);
        }
    }

    public void PlayFX()
    {
        Play(m_defaultPosition, Quaternion.identity, m_FX.transform.localScale);
    }

    public void PlayFX(Vector3 position)
    {
        Play(position, Quaternion.identity, m_FX.transform.localScale);
    }

    //public void PlayFX(Vector3 scaleMultiplier)
    //{
    //    Play(m_defaultPosition, Quaternion.identity, new Vector3
    //        (m_FX.transform.localScale.x * scaleMultiplier.x,
    //        m_FX.transform.localScale.y * scaleMultiplier.y,
    //        m_FX.transform.localScale.z * scaleMultiplier.z));
    //}
}
