// Assets/_Game/Scripts/UI/GemUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GemUI : MonoBehaviour
{
    [Header("Spend Panel")]
    [SerializeField] private GameObject spendPanel;
    [SerializeField] private Button btnOpenPanel;
    [SerializeField] private Button btnClosePanel;

    [Header("Spend Buttons")]
    [SerializeField] private Button btnSpeedBoost;
    [SerializeField] private Button btnExtraCustomers;
    [SerializeField] private TextMeshProUGUI txtSpeedBoostLabel;
    [SerializeField] private TextMeshProUGUI txtExtraCustomersLabel;

    [SerializeField] private Image imgSpeedBoost;
    [SerializeField] private Image imgExtraCustomers;
    [SerializeField] private Sprite spriteEnabled;
    [SerializeField] private Sprite spriteDisabled;

    [Header("Gem Earned Popup")]
    [SerializeField] private GameObject gemPopup;
    [SerializeField] private TextMeshProUGUI txtPopupAmount;

    private Coroutine _popup;

    void OnEnable()
    {
        EconomyManager.OnGemsChanged += UpdateGemDisplay;
        GemManager.OnGemEarned += ShowGemPopup;
        GemManager.OnSpeedBoostActivated += OnBoostStart;
        GemManager.OnSpeedBoostEnded += OnBoostEnd;
    }

    void OnDisable()
    {
        EconomyManager.OnGemsChanged -= UpdateGemDisplay;
        GemManager.OnGemEarned -= ShowGemPopup;
        GemManager.OnSpeedBoostActivated -= OnBoostStart;
        GemManager.OnSpeedBoostEnded -= OnBoostEnd;
    }

    void Start()
    {
        btnOpenPanel?.onClick.AddListener(() => spendPanel.SetActive(true));
        btnClosePanel?.onClick.AddListener(() => spendPanel.SetActive(false));
        btnSpeedBoost?.onClick.AddListener(OnSpeedBoostClicked);
        btnExtraCustomers?.onClick.AddListener(OnExtraCustomersClicked);

        if (txtSpeedBoostLabel) txtSpeedBoostLabel.text = GemManager.COST_SPEED_BOOST.ToString();
        if (txtExtraCustomersLabel) txtExtraCustomersLabel.text = GemManager.COST_EXTRA_CUSTOMERS.ToString();

        spendPanel?.SetActive(false);
        gemPopup?.SetActive(false);

        UpdateGemDisplay(EconomyManager.Instance.CurrentGems);
    }

    private void UpdateGemDisplay(int gems)
    {
        RefreshButtonStates(gems);
    }

    private void RefreshButtonStates(int gems)
    {
        if (btnSpeedBoost)
            btnSpeedBoost.interactable = gems >= GemManager.COST_SPEED_BOOST
                                         && !GemManager.Instance.IsSpeedBoostActive;
        if (btnExtraCustomers)
            btnExtraCustomers.interactable = gems >= GemManager.COST_EXTRA_CUSTOMERS;
        imgSpeedBoost.sprite = btnSpeedBoost.interactable ? spriteEnabled : spriteDisabled;
        imgExtraCustomers.sprite = btnExtraCustomers.interactable ? spriteEnabled : spriteDisabled;
    }

    private void OnSpeedBoostClicked() => GemManager.Instance.UseSpeedBoost(30f);
    private void OnExtraCustomersClicked() => GemManager.Instance.UseExtraCustomers(60f);

    private void OnBoostStart(float duration)
    {
        RefreshButtonStates(EconomyManager.Instance.CurrentGems);
        if (txtSpeedBoostLabel) txtSpeedBoostLabel.text = "Active";
    }

    private void OnBoostEnd()
    {
        if (txtSpeedBoostLabel) txtSpeedBoostLabel.text = GemManager.COST_SPEED_BOOST.ToString();
        RefreshButtonStates(EconomyManager.Instance.CurrentGems);
    }

    private void ShowGemPopup(int amount)
    {
        if (gemPopup == null) return;
        if (_popup != null) StopCoroutine(_popup);
        gemPopup.SetActive(false);
        _popup = StartCoroutine(PopupRoutine(amount));
    }

    private IEnumerator PopupRoutine(int amount)
    {
        if (txtPopupAmount) txtPopupAmount.text = $"+{amount} Gems";
        gemPopup.SetActive(true);
        yield return new WaitForSeconds(2f);
        gemPopup.SetActive(false);
    }
}
