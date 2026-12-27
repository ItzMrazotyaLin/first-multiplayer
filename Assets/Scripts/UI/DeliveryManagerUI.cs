using System;
using UnityEngine;

public class DeliveryManagerUI : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private Transform recipeTemplate;
    [SerializeField] private Transform vipRecipeTemplate;

    private void Awake()
    {
        recipeTemplate.gameObject.SetActive(false);

        if (vipRecipeTemplate != null)
        {
            vipRecipeTemplate.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        DeliveryManager.Instance.OnRecipeSpawned += DeliveryManager_OnRecipeSpawned;
        DeliveryManager.Instance.OnRecipeCompleted += DeliveryManager_OnRecipeCompleted;
        DeliveryManager.Instance.OnRecipeVipExpired += DeliveryManager_OnRecipeVipExpired;

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        foreach (Transform child in container)
        {
            if (child == recipeTemplate) continue;
            if (child == vipRecipeTemplate) continue;
            Destroy(child.gameObject);
        }

        foreach (DeliveryManager.WaitingRecipe waitingRecipe in DeliveryManager.Instance.GetWaitingRecipeList())
        {
            Transform templateToInstantiate = recipeTemplate;

            if (waitingRecipe.isVip && vipRecipeTemplate != null)
            {
                templateToInstantiate = vipRecipeTemplate;
            }

            Transform recipeTransform = Instantiate(templateToInstantiate, container);
            recipeTransform.gameObject.SetActive(true);
            recipeTransform.GetComponent<DeliveryManagerSingleUI>()
                .SetWaitingRecipe(waitingRecipe, DeliveryManager.Instance.GetVipDuration());
        }
    }

    private void DeliveryManager_OnRecipeSpawned(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void DeliveryManager_OnRecipeCompleted(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void DeliveryManager_OnRecipeVipExpired(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void OnDestroy()
    {
        if (DeliveryManager.Instance != null)
        {
            DeliveryManager.Instance.OnRecipeSpawned -= DeliveryManager_OnRecipeSpawned;
            DeliveryManager.Instance.OnRecipeCompleted -= DeliveryManager_OnRecipeCompleted;
            DeliveryManager.Instance.OnRecipeVipExpired -= DeliveryManager_OnRecipeVipExpired;
        }
    }
}
