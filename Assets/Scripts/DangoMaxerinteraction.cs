using UnityEngine;

public class DangoMaxerinteraction : MonoBehaviour
{
    [Header("References")]
    public DangoMixer dangoMixer;
    public GameObject dangoCanvas; // Alag Dango Machine Canvas
    public float interactionDistance = 3f;
    public Transform playerTransform;

    void Start()
    {
        if (dangoMixer == null) dangoMixer = GetComponent<DangoMixer>();
        if (dangoCanvas != null) dangoCanvas.SetActive(false);
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector3.Distance(playerTransform.position, transform.position);

        // Sirf tabhi active ho jab range mein ho AUR sabse paas wali machine yahi ho
        if (distance <= interactionDistance && IsClosestMachine(distance))
        {
            if (dangoCanvas != null && !dangoCanvas.activeSelf)
                dangoCanvas.SetActive(true);

            if (Input.GetKeyDown(KeyCode.F))
                TryRefillFromHands();

            if (Input.GetKeyDown(KeyCode.G))
                TryCraftDango();
        }
        else
        {
            if (dangoCanvas != null && dangoCanvas.activeSelf)
                dangoCanvas.SetActive(false);
        }
    }

    bool IsClosestMachine(float myDistance)
    {
        MachineInteraction matcha = FindObjectOfType<MachineInteraction>();
        if (matcha != null && matcha.playerTransform != null)
        {
            float matchaDist = Vector3.Distance(playerTransform.position, matcha.transform.position);
            if (matchaDist < myDistance) return false;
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
        if (dangoMixer == null) return;

        PickupSystem pickupSystem = FindPickupSystem();
        if (pickupSystem == null) return;

        GameObject heldObj = pickupSystem.GetHeldItem();
        if (heldObj == null) return;

        // Agar galti se mixer ka reference aa jaye toh ignore karega
        if (heldObj.GetComponent<DangoMixer>() != null) return;

        IngredientPacket packet = heldObj.GetComponent<IngredientPacket>();
        if (packet == null) return;

        dangoMixer.RefillMachine(packet);

        if (packet.currentAmount <= 0f)
        {
            pickupSystem.DropItem();
        }
    }

    void TryCraftDango()
    {
        if (dangoMixer == null) return;

        PickupSystem pickupSystem = FindPickupSystem();
        Transform holdPt = (pickupSystem != null) ? pickupSystem.holdPoint : null;

        dangoMixer.MakeDango(holdPt);
    }
}