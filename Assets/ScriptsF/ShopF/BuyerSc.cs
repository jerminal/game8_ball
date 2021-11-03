using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BuyerSc : MonoBehaviour
{
    /// <summary>
    /// /////////
    /// </summary>

    public static UnityEvent m_OnSuccessfulPurchase = new UnityEvent();
    public static UnityEvent m_OnUnSuccessfulPurchase = new UnityEvent();

    private void Start()
    {
        MainMenuManagerSc.m_OnTryBuyCarItem.AddListener(TryBuyItem);
    }

    private void OnDestroy()
    {
        MainMenuManagerSc.m_OnTryBuyCarItem.RemoveListener(TryBuyItem);
    }

    private void TryBuyItem<T>(T obj) where T : IBuyable
    {
        int price = obj.GetPrice();

        if (price <= WalletSc.Currency && !obj.PlayerAccessibility)
        {
            WalletSc.ChangeCurrencyCount(- price);
            obj.PlayerAccessibility = true;
            m_OnSuccessfulPurchase.Invoke();
        }
        else
        {
            m_OnUnSuccessfulPurchase.Invoke();
        }
    }
}
