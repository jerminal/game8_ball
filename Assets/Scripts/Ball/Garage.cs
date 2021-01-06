using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Garage : ScriptableObject
{
    public CarItem[] m_carItems;
    [SerializeField] private int m_playerDefaultCarItemIndex;

    public int PlayerCurrentCarItemIndex
    {
        get
        {
            return PlayerPrefs.GetInt("PlayerCurrentCarItemIndex", m_playerDefaultCarItemIndex);
        }
        set
        {
            PlayerPrefs.SetInt("PlayerCurrentCarItemIndex", value);
        }
    }

    public CarItem GetPlayerCarItem()
    {
        return m_carItems[PlayerCurrentCarItemIndex];
    }

    public CarItem[] GetBotCarItemsArray(int count, bool isPlayerCurrentCarItemUsed)
    {
        CarItem[] carItems = new CarItem[count];
        bool[] m_usedCarItemsArray = new bool[m_carItems.Length];

        if (isPlayerCurrentCarItemUsed)
        {
            m_usedCarItemsArray[PlayerCurrentCarItemIndex] = true;
        }        

        int randomIndex;        

        for (int i = 0; i < carItems.Length; i++)
        {
            do
            {
                randomIndex = UnityEngine.Random.Range(0, m_carItems.Length);
            }
            while (m_usedCarItemsArray[randomIndex] == true);

            m_usedCarItemsArray[randomIndex] = true;
            carItems[i] = m_carItems[randomIndex];
        }

        return carItems;
    }

    public int GetTotalCountOfCars()
    {
        return m_carItems.Length;
    }
}
