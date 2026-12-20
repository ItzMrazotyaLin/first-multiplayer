using TMPro;
using UnityEngine;

public class CounterUnlockSpot : BaseCounter
{
    [SerializeField] private int unlockCost;
    [SerializeField] private GameObject targetCounterPrefab;
    [SerializeField] private GameObject unlockPrompt;
    [SerializeField] private TextMeshProUGUI costText;

    private bool isUnlocked;

    private void Start()
    {
        costText.text = "$" + unlockCost.ToString();
    }

    public override void Interact(Player player)
    {
        if (isUnlocked)
        {
            return;
        }

        if (MoneyManager.Instance.TrySpendMoney(unlockCost))
        {
            Unlock();
        }
    }

    private void Unlock()
    {
        isUnlocked = true;

        if (targetCounterPrefab != null)
        {
            Instantiate(targetCounterPrefab, transform.position, transform.rotation);
        }
        else
        {
            Debug.LogError("CounterUnlockSpot has no target counter assigned!", this);
        }

        unlockPrompt.SetActive(false);
        gameObject.SetActive(false);
    }
}
