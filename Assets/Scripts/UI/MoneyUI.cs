using System;
using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;

    private void Start()
    {
        MoneyManager.Instance.OnMoneyChanged += MoneyManager_OnMoneyChanged;

        UpdateVisual();
    }

    private void MoneyManager_OnMoneyChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        moneyText.text = "$" + MoneyManager.Instance.GetCurrentMoney().ToString();
    }

    private void OnDestroy()
    {
        if (MoneyManager.Instance != null)
        {
            MoneyManager.Instance.OnMoneyChanged -= MoneyManager_OnMoneyChanged;
        }
    }
}
