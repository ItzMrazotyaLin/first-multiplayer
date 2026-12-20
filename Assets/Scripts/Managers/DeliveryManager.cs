using System;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public static DeliveryManager Instance { get; private set; }

    /// <summary>
    /// A single active delivery order: the recipe plus its VIP state.
    /// While <see cref="isVip"/> is true the order pays double (<see cref="recipeSO"/>.price * 2).
    /// </summary>
    public class DeliveryOrder
    {
        public RecipeSO recipeSO;
        public bool isVip;
        public float vipTimeRemaining;
        public float vipDuration;
    }

    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnDeliveryFailed;
    public event EventHandler OnDeliverySuccess;
    public event EventHandler<OnRecipeSuccessEventArgs> OnRecipeSuccess;
    public class OnRecipeSuccessEventArgs : EventArgs
    {
        public RecipeSO recipeSO;
        /// <summary>True when the order was delivered while the VIP bonus was still active.</summary>
        public bool isVip;
        /// <summary>Final payout for this delivery (price * 2 when VIP, otherwise price).</summary>
        public int payout;
    }

    [SerializeField] private RecipeListSO recipeListSO;
    [Header("VIP Orders")]
    [SerializeField] private float vipOrderChance = 0.25f;
    [SerializeField] private float vipDuration = 30f;

    private List<DeliveryOrder> waitingOrderList;
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 15f;
    private int waitingRecipesMax = 3;
    private int successfulRecipeAmount;

    private void Awake()
    {
        Instance = this;
        waitingOrderList = new List<DeliveryOrder>();
    }

    private void Update()
    {
        if (!KitchenGameManager.Instance.IsGamePlaying())
        {
            return;
        }
        spawnRecipeTimer -= Time.deltaTime;

        if (spawnRecipeTimer < 0f)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;
            if (waitingOrderList.Count < waitingRecipesMax)
            {
                RecipeSO waitingRecipeSO = recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)];
                bool isVip = UnityEngine.Random.value < vipOrderChance;
                DeliveryOrder deliveryOrder = new DeliveryOrder
                {
                    recipeSO = waitingRecipeSO,
                    isVip = isVip,
                    vipTimeRemaining = vipDuration,
                    vipDuration = vipDuration
                };
                waitingOrderList.Add(deliveryOrder);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }
        }

        UpdateVipTimers();
    }

    private void UpdateVipTimers()
    {
        for (int i = 0; i < waitingOrderList.Count; i++)
        {
            DeliveryOrder deliveryOrder = waitingOrderList[i];
            if (!deliveryOrder.isVip)
            {
                continue;
            }
            deliveryOrder.vipTimeRemaining -= Time.deltaTime;
            if (deliveryOrder.vipTimeRemaining <= 0f)
            {
                // VIP bonus expired: the order now pays the standard price.
                deliveryOrder.vipTimeRemaining = 0f;
                deliveryOrder.isVip = false;
            }
        }
    }

    public void DeliveryRecipe(PlateKitchenObject plateKitchenObject)
    {
        for (int i = 0; i < waitingOrderList.Count; i++)
        {
            DeliveryOrder waitingOrder = waitingOrderList[i];
            RecipeSO waitingRecipeSO = waitingOrder.recipeSO;

            if (waitingRecipeSO.kitchenObjectSOList.Count == plateKitchenObject.GetKitchenObjectSOList().Count)
            {
                bool plateContentsMathesRecipe = true;
                foreach (KitchenObjectSO recipeKitchenObjectSO in waitingRecipeSO.kitchenObjectSOList)
                {
                    bool ingredientFound = false;
                    foreach (KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())
                    {
                        if (plateKitchenObjectSO == recipeKitchenObjectSO)
                        {
                            ingredientFound = true;
                            break;
                        }
                    }
                    if (!ingredientFound)
                    {
                        plateContentsMathesRecipe = false;
                    }
                }
                if (plateContentsMathesRecipe)
                {
                    bool isVip = waitingOrder.isVip;
                    int payout = isVip ? waitingRecipeSO.price * 2 : waitingRecipeSO.price;
                    waitingOrderList.RemoveAt(i);
                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                    OnDeliverySuccess?.Invoke(this, EventArgs.Empty);
                    OnRecipeSuccess?.Invoke(this, new OnRecipeSuccessEventArgs
                    {
                        recipeSO = waitingRecipeSO,
                        isVip = isVip,
                        payout = payout
                    });
                    successfulRecipeAmount++;
                    return;
                }
            }
        }
        //Invalid receipt
        OnDeliveryFailed?.Invoke(this, EventArgs.Empty);
    }

    public List<DeliveryOrder> GetWaitingOrderList()
    {
        return waitingOrderList;
    }

    /// <summary>
    /// Backward compatible accessor: returns only the recipes of the waiting orders.
    /// </summary>
    public List<RecipeSO> GetWaitingRecipeSOList()
    {
        List<RecipeSO> waitingRecipeSOList = new List<RecipeSO>(waitingOrderList.Count);
        for (int i = 0; i < waitingOrderList.Count; i++)
        {
            waitingRecipeSOList.Add(waitingOrderList[i].recipeSO);
        }
        return waitingRecipeSOList;
    }

    public int GetSuccessfulRecipeAmount()
    {
        return successfulRecipeAmount;
    }
}
