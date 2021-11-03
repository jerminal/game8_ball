using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CurrencyChangeEvent : UnityEvent<int> { }

public class WalletSc : MonoBehaviour
{
    /// <summary>
    /// ////////
    /// </summary>

    public static CurrencyChangeEvent m_OnCurrencyCountChange = new CurrencyChangeEvent();

    public static int Currency
    {
        get
        {
            return PlayerPrefs.GetInt("Currency", 0);
        }
        set
        {
            PlayerPrefs.SetInt("Currency", value);
        }
    }    

    public static void ChangeCurrencyCount(int addedCurrency)
    {
        Currency += addedCurrency;

        m_OnCurrencyCountChange.Invoke(Currency);
    }
}
