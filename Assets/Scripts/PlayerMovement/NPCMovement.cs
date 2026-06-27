using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TMPro; // Using TextMeshPro for crisp world-space text

[RequireComponent(typeof(NavMeshAgent))]
public class NPCMovement : MonoBehaviour
{
    [Header("Patrol Settings")]
    [Tooltip("Drag your patrol point GameObjects into this list in the inspector.")]
    [SerializeField] private List<Transform> patrolPoints = new List<Transform>();
    [SerializeField] private float minRemainingDistance = 0.5f;

    [Header("UI Dialogue Settings")]
    [Tooltip("Drag the child Canvas or TextMeshPro object here.")]
    [SerializeField] private GameObject dialoguePopup;
    [SerializeField] private string firstLocationMessage = "Can I get one of this please?";

    private NavMeshAgent agent;
    private int currentPointIndex = 0;
    private bool hasArrived = false;
    private TMP_Text popupText;
    private Transform mainCameraTransform;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Cache the camera's transform for the billboard rotation look
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }

        if (dialoguePopup != null)
        {
            popupText = dialoguePopup.GetComponentInChildren<TMP_Text>();
            dialoguePopup.SetActive(false); // Hide at start
        }

        if (patrolPoints.Count > 0)
        {
            SendToLocation();
        }
    }

    void Update()
    {
        if (patrolPoints.Count == 0) return;

        // 1. Check arrival
        if (!hasArrived && !agent.pathPending && agent.remainingDistance <= minRemainingDistance)
        {
            hasArrived = true;
            agent.ResetPath();

            if (currentPointIndex == 0)
            {
                ShowDialogue(firstLocationMessage);
            }
        }

        // 2. Handle 'E' input to leave
        if (hasArrived && Input.GetKeyDown(KeyCode.E))
        {
            if (dialoguePopup != null) dialoguePopup.SetActive(false);

            AdvanceToNextIndex();
            SendToLocation();
        }
    }

    // LateUpdate runs after movement, perfect for updating camera-facing rotations
    void LateUpdate()
    {
        // "Billboard" effect: forces the text to look directly at the camera
        if (dialoguePopup != null && dialoguePopup.activeSelf && mainCameraTransform != null)
        {
            dialoguePopup.transform.LookAt(dialoguePopup.transform.position + mainCameraTransform.rotation * Vector3.forward,
                                           mainCameraTransform.rotation * Vector3.up);
        }
    }

    void AdvanceToNextIndex()
    {
        currentPointIndex = (currentPointIndex + 1) % patrolPoints.Count;
    }

    void SendToLocation()
    {
        hasArrived = false;
        agent.SetDestination(patrolPoints[currentPointIndex].position);
    }

    void ShowDialogue(string message)
    {
        if (dialoguePopup != null)
        {
            if (popupText != null)
            {
                popupText.text = message;
            }
            dialoguePopup.SetActive(true);
        }
    }
}