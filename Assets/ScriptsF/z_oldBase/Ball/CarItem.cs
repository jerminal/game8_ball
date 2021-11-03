using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class CarItem : ScriptableObject, IBuyable
{
    public string m_name;
    public GameObject m_prefab;
    public Sprite m_bigIcon;
    public Sprite m_smallIcon;
    [SerializeField] private int m_price;
    [SerializeField] private bool m_isDefaultItem;

    public bool PlayerAccessibility
    {
        get
        {
            if (m_isDefaultItem)
            {
                return true;
            }

            return PlayerPrefs.HasKey(m_name);
        }
        set
        {
            PlayerPrefs.SetString(m_name, m_name);
        }
    }

    public int GetPrice()
    {
        return m_price;
    }
}
