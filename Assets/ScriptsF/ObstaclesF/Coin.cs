using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            WalletSc.ChangeCurrencyCount(1);
            FindObjectOfType<LevelController>().CounterOfCollectedCoins++;

            GetComponentInParent<FXController>().PlayFX();

            Destroy(transform.parent.gameObject);
        }
    }
}
