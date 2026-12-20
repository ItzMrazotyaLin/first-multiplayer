using System;
using TMPro;
using UnityEngine;

public class GamePlayingClockUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    private int lastSeconds = -1;

    private void Start()
    {
        KitchenGameManager.Instance.OnStateChanged += KitchenGameManager_OnStateChanged;
        Hide();
    }

    private void KitchenGameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (KitchenGameManager.Instance.IsGamePlaying())
        {
            lastSeconds = -1;
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void Update()
    {
        float timeLeft = KitchenGameManager.Instance.GetGamePlayingTimer();
        int totalSeconds = Mathf.CeilToInt(Mathf.Max(0f, timeLeft));

        if (totalSeconds != lastSeconds)
        {
            lastSeconds = totalSeconds;

            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            timerText.text = $"{minutes:00}:{seconds:00}";
            if (totalSeconds <= 15)
            {
                timerText.color = Color.red;
            }
            else
            {
                timerText.color = Color.white;
            }
        }
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (KitchenGameManager.Instance != null)
        {
            KitchenGameManager.Instance.OnStateChanged -= KitchenGameManager_OnStateChanged;
        }
    }
}
