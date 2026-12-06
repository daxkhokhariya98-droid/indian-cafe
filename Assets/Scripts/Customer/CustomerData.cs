using UnityEngine;

[CreateAssetMenu(fileName = "NewCustomerData", menuName = "Cafe/Customer Data")]
public class CustomerData : ScriptableObject
{
    public string customerID;
    public string requestedItem;
}