using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DanielLochner.Assets.SimpleScrollSnap;

public class BuyButtonEvent : UnityEvent<CarItem> { }

public class MainMenuManagerSc : MonoBehaviour
{
    /// <summary>
    /// /////////////////////////
    /// </summary>

    [SerializeField] private GameObject m_mainPool;
    [SerializeField] private GameObject m_firstScreen;
    [SerializeField] private GameObject m_secondScreen;//
    [SerializeField] private GameObject m_chooseLevelScreen;
    [SerializeField] private GameObject m_settingButtonGroup;
    [SerializeField] private TMP_Text m_currencyText;//
    [SerializeField] private TMP_Text m_playerNameText;//del
    [SerializeField] private GameObject m_playerNamePopUp;//
    [SerializeField] private TMP_InputField m_inputField;//
    [SerializeField] private Image m_currentCarImage;//
    [SerializeField] private TMP_Text m_currentCarName;//
    [SerializeField] private GameObject m_scrollSnapContent;//
    [SerializeField] private GameObject m_scrollSnapItemPrefab;//
    [SerializeField] private Garage m_garage;//
    [SerializeField] private GameObject m_playButton2;//
    [SerializeField] private GameObject m_buyButton;
    private TMP_Text m_buyButtonText;//
    [SerializeField] private GameObject m_moneyPopUp;//
    [SerializeField] private SimpleScrollSnap m_simpleScrollSnap;//
    private int m_currentScrollSnapItemIndex;//

    public static BuyButtonEvent m_OnTryBuyCarItem = new BuyButtonEvent();//

    public static string PlayerName//
    {
        get
        {
            return PlayerPrefs.GetString("PlayerName", "Player#1234");
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                PlayerPrefs.SetString("PlayerName", "Player#1234");
            }
            else
            {
                PlayerPrefs.SetString("PlayerName", value);
            }            
        }
    }

    [Header("ProVersion")]
    [SerializeField] private GameObject _previewForProVersion;
    [SerializeField] private GameObject _bannerForProVersion;
    [SerializeField] private GameObject _cancelProVersionButton;
    [SerializeField] private GameObject _cancelProVersionScreen;
    [SerializeField] private GameObject _cancelProVersionText_1;
    [SerializeField] private GameObject _cancelProVersionText_2;

    [Header("Subscription")]
    //[SerializeField] private GameObject _bannerForPremiumVersion;
    [SerializeField] private GameObject _subscriptionScreen;

    private bool PreviewForProVersionShown
    {
        get
        {
            return PlayerPrefs.HasKey("PreviewForProVersionShown");
        }
        set
        {
            PlayerPrefs.SetInt("PreviewForProVersionShown", 1);
        }
    }

    void Start()
    {
        //m_buyButtonText = m_buyButton.GetComponentInChildren<TMP_Text>();

        //SetCurrencyCounter(Wallet.Currency);
        //SetPlayerNameText();

        //m_currentCarImage.sprite = m_garage.GetPlayerCarItem().m_bigIcon;

        //FillScrollSnapContent();
        //m_simpleScrollSnap.enabled = true;

        //Wallet.m_OnCurrencyCountChange.AddListener(SetCurrencyCounter);
        //m_simpleScrollSnap.onNearestPanelChanged.AddListener(SetUIElementsForCurrentCarItem);
        //Buyer.m_OnSuccessfulPurchase.AddListener(delegate { SetUIElementsForCurrentCarItem(m_currentScrollSnapItemIndex); });
        //Buyer.m_OnUnSuccessfulPurchase.AddListener(SetMoneyPopUp);

        // if (AppsFlyerObjectScript.Instance.Pro_Version == ProVersionStatus.True)
        // {
        //     SetProVersionUI();
        // }

        // AppsFlyerObjectScript.Instance._OnProVersionPurchased.AddListener(SetProVersionUI);
        // PurchaserScript.Instance.subscriptionAvailability.AddListener(SetPremiumVersionUI);
    }

    private void OnDestroy()
    {
        //Wallet.m_OnCurrencyCountChange.RemoveListener(SetCurrencyCounter);
        //m_simpleScrollSnap.onNearestPanelChanged.RemoveListener(SetUIElementsForCurrentCarItem);
        //Buyer.m_OnSuccessfulPurchase.RemoveListener(delegate { SetUIElementsForCurrentCarItem(m_currentScrollSnapItemIndex); });
        //Buyer.m_OnUnSuccessfulPurchase.RemoveListener(SetMoneyPopUp);

        // AppsFlyerObjectScript.Instance._OnProVersionPurchased.RemoveListener(SetProVersionUI);
        // PurchaserScript.Instance.subscriptionAvailability.RemoveListener(SetPremiumVersionUI);
    }

    public void CloseProVersionPreview()
    {
        _previewForProVersion.SetActive(false);
    }

    public void SetProVersionUI()
    {
        if (!PreviewForProVersionShown)
        {
            PreviewForProVersionShown = true;
            _previewForProVersion.SetActive(true);
        }

        _bannerForProVersion.SetActive(true);
        _cancelProVersionButton.SetActive(true);
        //
        _subscriptionScreen.SetActive(false);
    }

    public void CloseProVersionUI()
    {
        _previewForProVersion.SetActive(false);
        _bannerForProVersion.SetActive(false);
        _cancelProVersionButton.SetActive(false);
    }

    public void CancelProVersionButton()
    {
        _cancelProVersionScreen.SetActive(true);
        _cancelProVersionText_1.SetActive(true);
        _cancelProVersionText_2.SetActive(false);
    }

    public void CancelProVersionYesButton()
    {
        _cancelProVersionText_1.SetActive(false);
        _cancelProVersionText_2.SetActive(true);
    }

    public void CancelProVersionNoButton()
    {
        _cancelProVersionScreen.SetActive(false);
    }

    public void CancelProVersionOkButton()
    {
        // AppsFlyerObjectScript.Instance.CancelProVersion();
        CloseProVersionUI();

        _cancelProVersionScreen.SetActive(false);
    }

    private void SetPremiumVersionUI(bool isEnabled)
    {
        // if (!isEnabled && AppsFlyerObjectScript.Instance.Pro_Version == ProVersionStatus.True)
        // {
        //     return;
        // }

        //_bannerForPremiumVersion.SetActive(isEnabled);
        _subscriptionScreen.SetActive(!isEnabled);
    }

    public void BuySubscription()
    {
        // PurchaserScript.Instance.BuySubscription();
    }

    public void RestorePurchasesBtn()
    {
        //AudioEngineScript.Instance.PlayButtonSound();

        // PurchaserScript.Instance.RestorePurchases();
    }

    public void ContactUsButton()
    {
        // if (AppsFlyerObjectScript.Instance.Pro_Version == ProVersionStatus.True)
        // {
        //     Application.OpenURL("mailto:support@roll-a-ball-race.com");
        // }
        // else
        // {
            Application.OpenURL("mailto:inform@hesperus.ltd");
        // }
    }

    public void PrivacyPolicyBtn()
    {
        //AudioEngineScript.Instance.PlayButtonSound();

        Application.OpenURL("https://docs.google.com/document/d/1ou49lzHA-FD81uwBkSGYHUU_f2sSvvTa5-hi2bxvmNg/");
    }

    public void TermOfUsesBtn()
    {
        //AudioEngineScript.Instance.PlayButtonSound();

        Application.OpenURL("https://docs.google.com/document/d/1eGIQ4J9-7qFO4MscIIuUZG5H3Myz-2eofVfUlpFlKUs");
    }

    private void SetCurrencyCounter(int countOfCurrency)
    {
        m_currencyText.text = countOfCurrency.ToString();
    }

    public void SettingsButton()
    {
        m_settingButtonGroup.SetActive(!m_settingButtonGroup.activeSelf);
    }

    public void ChangePlayerNameButton()
    {
        m_playerNamePopUp.SetActive(true);
        m_inputField.enabled = true;
        m_inputField.ActivateInputField();
    }

    private void SetPlayerNameText()
    {
        m_inputField.text = PlayerName;
    }

    public void SetPlayerName(string name)
    {
        PlayerName = name;
        m_inputField.enabled = false;
        m_playerNamePopUp.SetActive(false);
    }

    public void BackButton()
    {
        m_secondScreen.SetActive(false);
        m_firstScreen.SetActive(true);
    }    

    public void PlayButton1()
    {
        m_firstScreen.SetActive(false);
        m_secondScreen.SetActive(true);
    }

    public void PlayButton2()
    {
        m_garage.PlayerCurrentCarItemIndex = m_currentScrollSnapItemIndex;

        LevelManagerSc.Instance.LoadTargetLevel();
    }

    public void ChooseLevelButton()
    {
        m_mainPool.SetActive(false);
        m_chooseLevelScreen.SetActive(true);
    }

    public void SetTargetLevelNumberButton()
    {
        m_chooseLevelScreen.SetActive(false);
        m_mainPool.SetActive(true);
        m_firstScreen.SetActive(false);
        m_secondScreen.SetActive(true);
    }

    private void FillScrollSnapContent()
    {
        int count = m_garage.GetTotalCountOfCars();
        //int playerIndex = m_garage.PlayerCurrentCarItemIndex;
        GameObject m_currentItem;

        for (int i = 0; i < count; i++)
        {            
            m_currentItem = Instantiate(m_scrollSnapItemPrefab, m_scrollSnapContent.transform);
            m_currentItem.GetComponent<Image>().sprite = m_garage.m_carItems[i].m_bigIcon;
            //m_currentItem.GetComponentInChildren<TMP_Text>().text = m_garage.m_carItems[i].GetPrice().ToString();
        }
    }

    private void SetUIElementsForCurrentCarItem(int carItemIndex)
    {
        m_currentScrollSnapItemIndex = carItemIndex;

        m_currentCarName.text = m_garage.m_carItems[carItemIndex].m_name;
        m_currentCarImage.sprite = m_garage.m_carItems[carItemIndex].m_bigIcon;
        m_playButton2.SetActive(m_garage.m_carItems[carItemIndex].PlayerAccessibility);
        m_buyButtonText.text = m_garage.m_carItems[carItemIndex].GetPrice().ToString();
        m_buyButton.SetActive(!m_garage.m_carItems[carItemIndex].PlayerAccessibility);
    }

    public void BuyButton()
    {
        m_OnTryBuyCarItem.Invoke(m_garage.m_carItems[m_currentScrollSnapItemIndex]);
    }

    private void SetMoneyPopUp()
    {
        m_moneyPopUp.SetActive(true);
    }

    public int DetermineIndexOfMostExpensiveCarItemFromAffordable()
    {
        int index = 0;
        int price = 0;

        for (int i = 0; i < m_garage.m_carItems.Length; i++)
        {
            if (m_garage.m_carItems[i].GetPrice() > price
                && !m_garage.m_carItems[i].PlayerAccessibility
                && m_garage.m_carItems[i].GetPrice() <= WalletSc.Currency)
            {
                price = m_garage.m_carItems[i].GetPrice();
                index = i;
            }
        }

        return index != 0 ? index : m_garage.PlayerCurrentCarItemIndex;
    }

    //private void SetScrollSnapContentInMostExpensiveCarItemPosition()
    //{
    //    int index = DetermineMostExpensiveFromInaccessibleCarItemIndex();
    //    RectTransform rectTransform = m_scrollSnapContent.GetComponent<RectTransform>();
    //    Vector3 position = rectTransform.localPosition;
    //    float itemWidth = rectTransform.rect.width / m_garage.m_carItems.Length;
                
    //    position.x = - itemWidth * index + itemWidth;
    //    rectTransform.localPosition = position;
    //}
}
