using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Buyer : MonoBehaviour
{
    public static UnityEvent m_OnSuccessfulPurchase = new UnityEvent();
    public static UnityEvent m_OnUnSuccessfulPurchase = new UnityEvent();

    private void Start()
    {
        MainMenuManager.m_OnTryBuyCarItem.AddListener(TryBuyItem);
    }

    private void OnDestroy()
    {
        MainMenuManager.m_OnTryBuyCarItem.RemoveListener(TryBuyItem);
    }

    private void TryBuyItem<T>(T obj) where T : IBuyable
    {
        int price = obj.GetPrice();

        if (price <= Wallet.Currency && !obj.PlayerAccessibility)
        {
            Wallet.ChangeCurrencyCount(- price);
            obj.PlayerAccessibility = true;
            m_OnSuccessfulPurchase.Invoke();
        }
        else
        {
            m_OnUnSuccessfulPurchase.Invoke();
        }
    }
}
