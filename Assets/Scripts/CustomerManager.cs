using UnityEngine;

public class CustomerManager : MonoBehaviour
{
    public GameObject customerPrefab;
    public Transform spawnPoint;
    public Transform counterPoint;
    public Transform exitPoint;

    [Header("UI References")]
    public OrderUIController orderUI;
    public QuestTrackerController questTracker;

    [Header("Player References")]
    public Transform player;
    public GameObject interactionText;

    private GameObject currentCustomer;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            SpawnCustomer();
        }
    }

    public void SpawnCustomer()
    {
        if (customerPrefab == null ||
            spawnPoint == null ||
            counterPoint == null ||
            exitPoint == null ||
            orderUI == null ||
            questTracker == null ||
            player == null ||
            interactionText == null)
        {
            Debug.LogError("CustomerManager references are missing!");
            return;
        }

        if (currentCustomer != null)
        {
            Debug.LogWarning("A customer is already active!");
            return;
        }

        currentCustomer = Instantiate(
            customerPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        CustomerController controller =
            currentCustomer.GetComponent<CustomerController>();

        if (controller != null)
        {
            controller.SetOrderUI(orderUI);
            controller.SetQuestTracker(questTracker);
            controller.SetPlayer(player, interactionText);
            controller.SetExitPoint(exitPoint);

            controller.WalkToCounter(counterPoint);
        }
        else
        {
            Debug.LogError("CustomerController is missing!");
        }
    }
}