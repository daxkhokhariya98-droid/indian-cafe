using UnityEngine;
using TMPro;

public class DangoMixer : MonoBehaviour
{
    [Header("Machine Fill Levels (Max 100%)")]
    public float flourAmount = 0f;
    public float milkAmount = 0f;
    public float sweetenerAmount = 0f;

    [Header("UI Text Displays on Machine")]
    public TextMeshProUGUI flourText;
    public TextMeshProUGUI milkText;
    public TextMeshProUGUI sweetenerText;

    [Header("Crafting Settings")]
    public GameObject dangoPrefab;
    public Transform spawnPoint;

    void Update()
    {
        if (flourText) flourText.text = "Flour: " + Mathf.RoundToInt(flourAmount) + "%";
        if (milkText) milkText.text = "Milk: " + Mathf.RoundToInt(milkAmount) + "%";
        if (sweetenerText) sweetenerText.text = "Sweetener: " + Mathf.RoundToInt(sweetenerAmount) + "%";
    }

    public void RefillMachine(IngredientPacket packet)
    {
        if (packet == null) return;

        if (packet.type == IngredientType.Flour)
        {
            float spaceNeeded = 100f - flourAmount;
            if (spaceNeeded > 0)
                flourAmount += packet.TransferIngredient(spaceNeeded);
        }
        else if (packet.type == IngredientType.Milk)
        {
            float spaceNeeded = 100f - milkAmount;
            if (spaceNeeded > 0)
                milkAmount += packet.TransferIngredient(spaceNeeded);
        }
        else if (packet.type == IngredientType.Sweetener)
        {
            float spaceNeeded = 100f - sweetenerAmount;
            if (spaceNeeded > 0)
                sweetenerAmount += packet.TransferIngredient(spaceNeeded);
        }
    }

    public bool MakeDango(Transform holdPoint)
    {
        if (flourAmount >= 25f && milkAmount >= 25f && sweetenerAmount >= 25f)
        {
            flourAmount -= 25f;
            milkAmount -= 25f;
            sweetenerAmount -= 25f;

            if (dangoPrefab != null)
            {
                if (holdPoint != null && holdPoint.childCount == 0)
                {
                    GameObject dango = Instantiate(dangoPrefab, holdPoint.position, holdPoint.rotation);
                    dango.transform.SetParent(holdPoint);
                    dango.transform.localPosition = Vector3.zero;
                    dango.transform.localRotation = Quaternion.identity;

                    Rigidbody rb = dango.GetComponent<Rigidbody>();
                    if (rb != null) { rb.isKinematic = true; rb.useGravity = false; }
                }
                else if (spawnPoint != null)
                {
                    Instantiate(dangoPrefab, spawnPoint.position, spawnPoint.rotation);
                }
            }

            Debug.Log("Dango Crafted & Spawned!");
            return true;
        }
        else
        {
            Debug.Log("Ingredients shortage in machine!");
            return false;
        }
    }
}