using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UniversalCloseButtonScript : MonoBehaviour
{
    [SerializeField] private GameObject _objectToClose;

    private Button _button;
        
    void Start()
    {
        _button = GetComponent<Button>();

        _button.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(Close);
    }

    private void Close()
    {
        _objectToClose.SetActive(false);
    }
}
