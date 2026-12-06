using UnityEngine;

public class MachineInteraction : MonoBehaviour
{
    [Header("References")]
    public MatchaMachine matchaMachine;
    public GameObject machineCanvas; 
    public float interactionDistance = 3f;
    public Transform playerTransform; 

    void Start()
    {
        if (matchaMachine == null) matchaMachine = GetComponent<MatchaMachine>();
        if (machineCanvas != null) machineCanvas.SetActive(false);
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector3.Distance(playerTransform.position, transform.position);

        if (distance <= interactionDistance && IsClosestMachine(distance))
        {
            if (machineCanvas != null && !machineCanvas.activeSelf)
                machineCanvas.SetActive(true);

            if (Input.GetKeyDown(KeyCode.F))
                TryRefillFromHands();

            if (Input.GetKeyDown(KeyCode.G))
                TryCraftMatcha();
        }
        else
        {
            if (machineCanvas != null && machineCanvas.activeSelf)
                machineCanvas.SetActive(false);
        }
    }

    bool IsClosestMachine(float myDistance)
    {
        DangoMaxerinteraction dango = FindObjectOfType<DangoMaxerinteraction>();
        if (dango != null && dango.playerTransform != null)
        {
            float dangoDist = Vector3.Distance(playerTransform.position, dango.transform.position);
            if (dangoDist <= myDistance) return false; // Dango mixer zyada paas hai
        }
        return true;
    }

    PickupSystem FindPickupSystem()
    {
        PickupSystem pickup = playerTransform.GetComponent<PickupSystem>();
        if (pickup == null) pickup = playerTransform.GetComponentInChildren<PickupSystem>(true);
        if (pickup == null) pickup = playerTransform.GetComponentInParent<PickupSystem>();
        return pickup;
    }

    void TryRefillFromHands()
    {
        PickupSystem pickupSystem = FindPickupSystem();
        if (pickupSystem != null)
        {
            GameObject heldObj = pickupSystem.GetHeldItem();
            if (heldObj != null)
            {
                IngredientPacket packet = heldObj.GetComponent<IngredientPacket>();
                if (packet != null)
                {
                    matchaMachine.RefillMachine(packet);
                    if (packet.currentAmount <= 0) pickupSystem.DropItem();
                }
            }
        }
    }

    void TryCraftMatcha()
    {
        if (matchaMachine != null)
        {
            PickupSystem pickupSystem = FindPickupSystem();
            Transform holdPt = (pickupSystem != null) ? pickupSystem.holdPoint : null;

            matchaMachine.MakeMatchaLatte(holdPt);
        }
    }
}