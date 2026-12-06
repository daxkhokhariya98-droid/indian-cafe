using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class QuestTrackerController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject questTrackerPanel;
    public TMP_Text questOrderText;
    public TMP_Text questTimerText;
    public Button cancelOrderButton;

    [Header("Timer Settings")]
    public float orderTime = 120f;
    public bool countdown = true;
    public float timerSpeed = 1f;

    private float elapsedTime;
    private bool timerRunning;

    public event Action OnOrderCancelled;

    private void Start()
    {
        if (questTrackerPanel != null)
        {
            questTrackerPanel.SetActive(false);
        }

        if (cancelOrderButton != null)
        {
            cancelOrderButton.onClick.AddListener(CancelOrder);
        }
    }

    private void Update()
    {
        if (!timerRunning)
            return;

        elapsedTime += Time.deltaTime * timerSpeed;

        float displayedTime = countdown
            ? Mathf.Max(0, orderTime - elapsedTime)
            : elapsedTime;

        if (questTimerText != null)
        {
            questTimerText.text = FormatTime(displayedTime);
        }
    }

    public void AddOrder(string itemName)
    {
        elapsedTime = 0f;
        timerRunning = true;

        if (questTrackerPanel != null)
        {
            questTrackerPanel.SetActive(true);
        }

        if (questOrderText != null)
        {
            questOrderText.text = "Active Order: " + itemName;
        }

        if (questTimerText != null)
        {
            questTimerText.text = FormatTime(
                countdown ? orderTime : 0f
            );
        }

        Debug.Log("Quest Tracker Activated!");
    }

    public void CancelOrder()
    {
        if (!timerRunning)
            return;

        timerRunning = false;

        if (questTrackerPanel != null)
        {
            questTrackerPanel.SetActive(false);
        }

        OnOrderCancelled?.Invoke();

        Debug.Log("Quest cancelled!");
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        return minutes.ToString("00") + ":" +
               seconds.ToString("00");
    }
}