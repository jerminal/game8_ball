using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlowFX : MonoBehaviour
{    
    [SerializeField] private float m_flowSpeed;
    private MeshRenderer m_renderer;
    private float m_currOffset;

    private void Start()
    {
        m_renderer = GetComponent<MeshRenderer>();
    }

    void Update()
    {
        m_currOffset += Time.deltaTime * m_flowSpeed;
        m_renderer.material.SetTextureOffset("_MainTex", new Vector2(0, m_currOffset));
    }
}
