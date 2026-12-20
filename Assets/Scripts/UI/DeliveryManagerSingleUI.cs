using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DeliveryManagerSingleUI : MonoBehaviour
{
    [Header("Base References")]
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private TextMeshProUGUI recipeCostText;

    [SerializeField] private Transform iconContainer;
    [SerializeField] private Transform iconTemplate;

    [Header("VIP Visuals (all optional)")]
    [Tooltip("Card background image. Tinted gold while the VIP bonus is active.")]
    [SerializeField] private Image backgroundImage;
    [Tooltip("Badge object (e.g. 'VIP' label) shown while the VIP bonus is active.")]
    [SerializeField] private GameObject vipBadge;
    [Tooltip("Optional countdown text (e.g. '24s'). Only rewritten when the integer second changes.")]
    [SerializeField] private TextMeshProUGUI vipTimerText;
    [Tooltip("Optional fill bar showing the remaining VIP time (Image Type: Filled).")]
    [SerializeField] private Image vipTimerBar;
    [SerializeField] private Color vipBackgroundColor = new Color(1f, 0.84f, 0f, 1f);
    [SerializeField] private Color vipNameColor = new Color(1f, 0.84f, 0f, 1f);

    private DeliveryManager.DeliveryOrder order;
    private RecipeSO recipeSO;
    private bool vipVisualActive;
    private int lastVipSecondsShown = -1;
    private Color normalBackgroundColor;
    private Color normalNameColor;

    private void Awake()
    {
        iconTemplate.gameObject.SetActive(false);
        if (backgroundImage != null)
        {
            normalBackgroundColor = backgroundImage.color;
        }
        if (recipeNameText != null)
        {
            normalNameColor = recipeNameText.color;
        }
    }

    private void Update()
    {
        if (order == null)
        {
            return;
        }

        // Revert (or apply) card styling automatically when the VIP state changes (timer expiry).
        if (order.isVip != vipVisualActive)
        {
            ApplyVipVisuals(order.isVip);
        }

        if (!vipVisualActive)
        {
            return;
        }

        // Performance rule: rewrite the countdown text ONLY when the integer second
        // changes, so steady-state Update() produces 0 B of garbage per frame.
        int seconds = Mathf.CeilToInt(order.vipTimeRemaining);
        if (seconds != lastVipSecondsShown)
        {
            lastVipSecondsShown = seconds;
            RefreshVipTimerText();
        }

        RefreshVipTimerBar();
    }

    /// <summary>
    /// Backward compatible setup for a plain (non-VIP) recipe card.
    /// </summary>
    public void SetRecipeSO(RecipeSO recipeSO)
    {
        this.order = null;
        this.recipeSO = recipeSO;
        RefreshBaseVisuals();
        ApplyVipVisuals(false);
    }

    /// <summary>
    /// Sets up the card for an active order, including its VIP state.
    /// </summary>
    public void SetOrder(DeliveryManager.DeliveryOrder order)
    {
        this.order = order;
        this.recipeSO = order.recipeSO;
        lastVipSecondsShown = -1;
        RefreshBaseVisuals();
        ApplyVipVisuals(order.isVip);
    }

    private void RefreshBaseVisuals()
    {
        recipeNameText.text = recipeSO.recipeName;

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

    private void ApplyVipVisuals(bool vip)
    {
        vipVisualActive = vip;

        if (vipBadge != null)
        {
            vipBadge.SetActive(vip);
        }
        if (vipTimerText != null)
        {
            vipTimerText.gameObject.SetActive(vip);
        }
        if (vipTimerBar != null)
        {
            vipTimerBar.gameObject.SetActive(vip);
        }
        if (backgroundImage != null)
        {
            backgroundImage.color = vip ? vipBackgroundColor : normalBackgroundColor;
        }

        // Fallback highlight: if no dedicated VIP visuals are wired, tint the recipe name.
        if (vipBadge == null && backgroundImage == null && recipeNameText != null)
        {
            recipeNameText.color = vip ? vipNameColor : normalNameColor;
        }

        UpdatePriceText();

        if (vip)
        {
            RefreshVipTimerText();
            RefreshVipTimerBar();
        }
    }

    private void UpdatePriceText()
    {
        if (recipeCostText == null || recipeSO == null)
        {
            return;
        }
        // Show the 2x price while the VIP bonus is active, the normal price otherwise.
        int displayedPrice = vipVisualActive ? recipeSO.price * 2 : recipeSO.price;
        recipeCostText.text = "$" + displayedPrice.ToString();
    }

    private void RefreshVipTimerText()
    {
        if (vipTimerText == null || order == null)
        {
            return;
        }
        int seconds = Mathf.CeilToInt(order.vipTimeRemaining);
        lastVipSecondsShown = seconds;
        vipTimerText.text = seconds.ToString() + "s";
    }

    private void RefreshVipTimerBar()
    {
        if (vipTimerBar == null || order == null)
        {
            return;
        }
        float duration = order.vipDuration > 0f ? order.vipDuration : 1f;
        vipTimerBar.fillAmount = Mathf.Clamp01(order.vipTimeRemaining / duration);
    }
}
