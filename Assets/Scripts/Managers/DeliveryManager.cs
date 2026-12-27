using System;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public static DeliveryManager Instance { get; private set; }

    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeVipExpired;
    public event EventHandler OnDeliveryFailed;
    public event EventHandler OnDeliverySuccess;
    public event EventHandler<OnRecipeSuccessEventArgs> OnRecipeSuccess;
    public class OnRecipeSuccessEventArgs : EventArgs
    {
        public RecipeSO recipeSO;
        public int payout;
    }

    public class WaitingRecipe
    {
        public RecipeSO recipeSO;
        public bool isVip;
        public float vipTimeRemaining;
    }

    [SerializeField] private RecipeListSO recipeListSO;
    [Range(0f, 1f)]
    [SerializeField] private float vipOrderChance = 0.25f;
    [SerializeField] private float vipDuration = 30f;

    private List<WaitingRecipe> waitingRecipeList;
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 15f;
    private int waitingRecipesMax = 3;
    private int successfulRecipeAmount;

    private void Awake()
    {
        Instance = this;
        waitingRecipeList = new List<WaitingRecipe>();
    }

    private void Update()
    {
        if (!KitchenGameManager.Instance.IsGamePlaying())
        {
            return;
        }

        UpdateVipTimers();

        spawnRecipeTimer -= Time.deltaTime;

        if (spawnRecipeTimer < 0f)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;
            if (waitingRecipeList.Count < waitingRecipesMax)
            {
                RecipeSO waitingRecipeSO = recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)];
                bool isVip = UnityEngine.Random.value < vipOrderChance;
                WaitingRecipe waitingRecipe = new WaitingRecipe
                {
                    recipeSO = waitingRecipeSO,
                    isVip = isVip,
                    vipTimeRemaining = vipDuration
                };
                waitingRecipeList.Add(waitingRecipe);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void UpdateVipTimers()
    {
        bool anyVipOrderExpired = false;

        foreach (WaitingRecipe waitingRecipe in waitingRecipeList)
        {
            if (!waitingRecipe.isVip)
            {
                continue;
            }

            waitingRecipe.vipTimeRemaining -= Time.deltaTime;

            if (waitingRecipe.vipTimeRemaining <= 0f)
            {
                waitingRecipe.vipTimeRemaining = 0f;
                waitingRecipe.isVip = false;
                anyVipOrderExpired = true;
            }
        }

        if (anyVipOrderExpired)
        {
            OnRecipeVipExpired?.Invoke(this, EventArgs.Empty);
        }
    }

    public void DeliveryRecipe(PlateKitchenObject plateKitchenObject)
    {
        int bestMatchIndex = -1;
        WaitingRecipe bestMatch = null;

        for (int i = 0; i < waitingRecipeList.Count; i++)
        {
            WaitingRecipe waitingRecipe = waitingRecipeList[i];

            if (!PlateMatchesRecipe(plateKitchenObject, waitingRecipe.recipeSO))
            {
                continue;
            }

            if (IsBetterMatch(waitingRecipe, bestMatch))
            {
                bestMatch = waitingRecipe;
                bestMatchIndex = i;
            }
        }

        if (bestMatchIndex == -1)
        {
            //Invalid recipe
            OnDeliveryFailed?.Invoke(this, EventArgs.Empty);
            return;
        }

        int payout = bestMatch.recipeSO.price;
        if (bestMatch.isVip)
        {
            payout = bestMatch.recipeSO.price * 2;
        }

        waitingRecipeList.RemoveAt(bestMatchIndex);
        OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
        OnDeliverySuccess?.Invoke(this, EventArgs.Empty);
        OnRecipeSuccess?.Invoke(this, new OnRecipeSuccessEventArgs
        {
            recipeSO = bestMatch.recipeSO,
            payout = payout
        });
        successfulRecipeAmount++;
    }

    private bool PlateMatchesRecipe(PlateKitchenObject plateKitchenObject, RecipeSO recipeSO)
    {
        if (recipeSO.kitchenObjectSOList.Count != plateKitchenObject.GetKitchenObjectSOList().Count)
        {
            return false;
        }

        bool plateContentsMatchesRecipe = true;
        foreach (KitchenObjectSO recipeKitchenObjectSO in recipeSO.kitchenObjectSOList)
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
                plateContentsMatchesRecipe = false;
            }
        }
        return plateContentsMatchesRecipe;
    }

    private bool IsBetterMatch(WaitingRecipe candidate, WaitingRecipe currentBestMatch)
    {
        if (currentBestMatch == null)
        {
            return true;
        }

        //Any active VIP order beats a non-VIP order
        if (candidate.isVip && !currentBestMatch.isVip)
        {
            return true;
        }

        //Among VIP orders, the one closest to expiring wins
        if (candidate.isVip && currentBestMatch.isVip && candidate.vipTimeRemaining < currentBestMatch.vipTimeRemaining)
        {
            return true;
        }

        //Otherwise keep the earlier match (oldest non-VIP order, ties keep the first VIP order)
        return false;
    }

    public List<WaitingRecipe> GetWaitingRecipeList()
    {
        return waitingRecipeList;
    }

    public float GetVipDuration()
    {
        return vipDuration;
    }

    public int GetSuccessfulRecipeAmount()
    {
        return successfulRecipeAmount;
    }
}
