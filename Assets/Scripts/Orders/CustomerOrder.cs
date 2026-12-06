using System;
using UnityEngine;

[Serializable]
public class CustomerOrder
{
    public string orderID;
    public string itemName;
    public Sprite itemIcon;
    public float elapsedTime;
    public OrderState state;
}