using System;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    public event EventHandler OnMoneyChanged;

    [SerializeField] private int startingMoney;

    private int currentMoney;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one MoneyManager instance");
        }

        Instance = this;
        currentMoney = startingMoney;
    }

    private void Start()
    {
        DeliveryManager.Instance.OnRecipeSuccess += DeliveryManager_OnRecipeSuccess;
    }

    private void DeliveryManager_OnRecipeSuccess(object sender, DeliveryManager.OnRecipeSuccessEventArgs e)
    {
        // VIP deliveries pay recipeSO.price * 2, standard deliveries pay recipeSO.price.
        // Falls back to the base price for any event that does not set a payout.
        AddMoney(e.payout > 0 ? e.payout : e.recipeSO.price);
    }

    private void AddMoney(int amount)
    {
        currentMoney += amount;
        OnMoneyChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool TrySpendMoney(int amount)
    {
        if (amount < 0 || currentMoney < amount)
        {
            return false;
        }

        currentMoney -= amount;
        OnMoneyChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public int GetCurrentMoney()
    {
        return currentMoney;
    }

    private void OnDestroy()
    {
        if (DeliveryManager.Instance != null)
        {
            DeliveryManager.Instance.OnRecipeSuccess -= DeliveryManager_OnRecipeSuccess;
        }
    }
}
