using UnityEngine;
using UnityEngine.AI;

public class CustomerController : MonoBehaviour
{
    private NavMeshAgent agent;

    private OrderUIController orderUI;
    private QuestTrackerController questTracker;

    private Transform player;
    private Transform exitPoint;

    private GameObject interactionText;

    private bool isAtCounter;
    private bool isInteracting;
    private bool isLeaving;
    private bool orderAccepted;

    public float interactionDistance = 3f;
    public string requestedItem;

    private string[] availableItems =
    {
        "Matcha Latte",
        "Coffee",
        "Green Tea",
        "Strawberry Milk"
    };

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void SetOrderUI(OrderUIController ui)
    {
        orderUI = ui;

        if (orderUI != null)
        {
            orderUI.OnOrderAccepted += HandleOrderAccepted;
            orderUI.OnOrderDenied += HandleOrderDenied;
        }
    }

    public void SetQuestTracker(QuestTrackerController tracker)
    {
        questTracker = tracker;

        if (questTracker != null)
        {
            questTracker.OnOrderCancelled += HandleOrderCancelled;
        }
    }

    public void SetPlayer(Transform playerTransform, GameObject interactionPrompt)
    {
        player = playerTransform;
        interactionText = interactionPrompt;

        if (interactionText != null)
        {
            interactionText.SetActive(false);
        }
    }

    public void SetExitPoint(Transform point)
    {
        exitPoint = point;
    }

    public void WalkToCounter(Transform counterPoint)
    {
        if (agent == null || counterPoint == null)
        {
            Debug.LogError("Customer or CounterPoint is missing!");
            return;
        }

        isAtCounter = false;
        agent.isStopped = false;
        agent.SetDestination(counterPoint.position);
    }

    private void Update()
    {
        if (isLeaving)
        {
            CheckExitArrival();
            return;
        }

        if (!isAtCounter)
        {
            CheckCounterArrival();
            return;
        }

        if (!isInteracting && !orderAccepted)
        {
            CheckPlayerInteraction();
        }
    }

    private void CheckCounterArrival()
    {
        if (agent == null || agent.pathPending || !agent.hasPath)
            return;

        if (agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            isAtCounter = true;
            agent.isStopped = true;

            GenerateRandomOrder();

            Debug.Log("Customer reached the counter!");
        }
    }

    private void GenerateRandomOrder()
    {
        requestedItem = availableItems[
            Random.Range(0, availableItems.Length)
        ];

        Debug.Log("Customer Order: " + requestedItem);
    }

    private void CheckPlayerInteraction()
    {
        if (player == null || interactionText == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        bool playerNearby = distance <= interactionDistance;

        interactionText.SetActive(playerNearby);

        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            isInteracting = true;
            interactionText.SetActive(false);

            if (orderUI != null)
            {
                orderUI.ShowOrder(requestedItem);
            }
        }
    }

    private void HandleOrderAccepted()
    {
        orderAccepted = true;
        isInteracting = false;

        if (interactionText != null)
        {
            interactionText.SetActive(false);
        }

        Debug.Log("Order accepted: " + requestedItem);

        if (questTracker != null)
        {
            questTracker.AddOrder(requestedItem);
        }
    }

    private void HandleOrderDenied()
    {
        Debug.Log("Order denied. Customer is leaving.");

        LeaveCafe();
    }

    private void HandleOrderCancelled()
    {
        Debug.Log("Order cancelled. Customer is leaving.");

        LeaveCafe();
    }

    private void LeaveCafe()
    {
        isLeaving = true;
        isInteracting = false;

        if (interactionText != null)
        {
            interactionText.SetActive(false);
        }

        if (exitPoint == null || agent == null)
        {
            Debug.LogError("ExitPoint or NavMeshAgent is missing!");
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(exitPoint.position);
    }

    private void CheckExitArrival()
    {
        if (agent == null || agent.pathPending || !agent.hasPath)
            return;

        if (agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            Debug.Log("Customer has left the cafe.");

            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (orderUI != null)
        {
            orderUI.OnOrderAccepted -= HandleOrderAccepted;
            orderUI.OnOrderDenied -= HandleOrderDenied;
        }

        if (questTracker != null)
        {
            questTracker.OnOrderCancelled -= HandleOrderCancelled;
        }
    }
}