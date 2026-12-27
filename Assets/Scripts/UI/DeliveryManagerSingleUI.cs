using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DeliveryManagerSingleUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private TextMeshProUGUI recipeCostText;
    [SerializeField] private TextMeshProUGUI vipTimerText;
    [SerializeField] private Image vipTimerBar;

    [SerializeField] private Transform iconContainer;
    [SerializeField] private Transform iconTemplate;

    private DeliveryManager.WaitingRecipe waitingRecipe;
    private float vipDuration;
    private int lastVipTimerSeconds = -1;

    private void Awake()
    {
        iconTemplate.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (waitingRecipe == null || !waitingRecipe.isVip)
        {
            return;
        }

        UpdateVipTimerVisual();
    }

    public void SetRecipeSO(RecipeSO recipeSO)
    {
        waitingRecipe = null;
        vipDuration = 0f;
        SetRecipe(recipeSO, false);
    }

    public void SetWaitingRecipe(DeliveryManager.WaitingRecipe waitingRecipe, float vipDuration)
    {
        this.waitingRecipe = waitingRecipe;
        this.vipDuration = vipDuration;
        SetRecipe(waitingRecipe.recipeSO, waitingRecipe.isVip);
        UpdateVipTimerVisual();
    }

    private void SetRecipe(RecipeSO recipeSO, bool isVip)
    {
        lastVipTimerSeconds = -1;

        recipeNameText.text = recipeSO.recipeName;
        if (isVip)
        {
            recipeCostText.text = $"${recipeSO.price * 2}";
        }
        else
        {
            recipeCostText.text = $"${recipeSO.price}";
        }

        foreach (Transform child in iconContainer)
        {
            if (child == iconTemplate) continue;
            Destroy(child.gameObject);
        }

        foreach (KitchenObjectSO kitchenObjectSO in recipeSO.kitchenObjectSOList)
        {
            Transform iconTransform = Instantiate(iconTemplate, iconContainer);
            iconTransform.gameObject.SetActive(true);
            iconTransform.GetComponent<Image>().sprite = kitchenObjectSO.sprite;
        }
    }

    private void UpdateVipTimerVisual()
    {
        if (waitingRecipe == null || !waitingRecipe.isVip)
        {
            return;
        }

        float vipTimeRemaining = waitingRecipe.vipTimeRemaining;

        if (vipTimerBar != null)
        {
            vipTimerBar.fillAmount = vipDuration > 0f
                ? Mathf.Clamp01(vipTimeRemaining / vipDuration)
                : 0f;
        }

        if (vipTimerText != null)
        {
            int vipTimerSeconds = Mathf.Max(0, Mathf.CeilToInt(vipTimeRemaining));
            if (vipTimerSeconds != lastVipTimerSeconds)
            {
                lastVipTimerSeconds = vipTimerSeconds;
                vipTimerText.text = vipTimerSeconds.ToString();
            }
        }
    }
}
