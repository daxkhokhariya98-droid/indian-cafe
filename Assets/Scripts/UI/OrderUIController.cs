using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class OrderUIController : MonoBehaviour
{
    public GameObject orderPanel;
    public TMP_Text orderText;

    public Button acceptButton;
    public Button denyButton;

    public event Action OnOrderAccepted;
    public event Action OnOrderDenied;

    private void Start()
    {
        if (orderPanel != null)
        {
            orderPanel.SetActive(false);
        }

        if (acceptButton != null)
        {
            acceptButton.onClick.AddListener(AcceptOrder);
        }

        if (denyButton != null)
        {
            denyButton.onClick.AddListener(DenyOrder);
        }
    }

    public void ShowOrder(string itemName)
    {
        if (orderPanel != null)
        {
            orderPanel.SetActive(true);
        }

        if (orderText != null)
        {
            orderText.text = "Customer Wants: " + itemName;
        }
    }

    public void AcceptOrder()
    {
        Debug.Log("Order Accepted!");

        OnOrderAccepted?.Invoke();

        HideOrder();
    }

    public void DenyOrder()
    {
        Debug.Log("Order Denied!");

        OnOrderDenied?.Invoke();

        HideOrder();
    }

    public void HideOrder()
    {
        if (orderPanel != null)
        {
            orderPanel.SetActive(false);
        }
    }
}