using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI; // Required for NavMeshAgent

[RequireComponent(typeof(NavMeshAgent))]
public class PlayerMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    public Camera mainCamera; // Renamed to avoid conflicts with obsolete built-in 'camera' property

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float inputSensitivity = 1f;

    [Header("Camera Follow Settings")]
    [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 10f, -5f); // Adjust this to set how high/far the camera sits


    //CHANGE THIS FOR CAMERA SMOOTHNESS
    [SerializeField] private float cameraSmoothTime = 0.2f; // Time taken to catch up to player (lower = faster)
    private Vector3 cameraVelocity = Vector3.zero;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        agent.updateRotation = true;

        // Automatically try to find the Main Camera if you forget to assign it in the inspector
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    void Update()
    {
        MovePlayer();
    }

    // Camera follow is best placed in LateUpdate to prevent jittery camera movement
    void LateUpdate()
    {
        if (mainCamera != null)
        {
            FollowPlayerWithCamera();
        }
    }

    void MovePlayer()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 movementDirection = new Vector3(horizontal, 0f, vertical).normalized;

        if (movementDirection.magnitude >= 0.1f)
        {
            Vector3 targetPosition = transform.position + movementDirection * inputSensitivity;
            agent.SetDestination(targetPosition);
        }
        else
        {
            if (agent.hasPath)
            {
                agent.ResetPath();
            }
        }
    }

    void FollowPlayerWithCamera()
    {
        // 1. Calculate the ideal position for the camera
        Vector3 targetCameraPosition = transform.position + cameraOffset;

        // 2. Smoothly slide the camera from its current position to the target position
        mainCamera.transform.position = Vector3.SmoothDamp(
            mainCamera.transform.position,
            targetCameraPosition,
            ref cameraVelocity,
            cameraSmoothTime
        );

        // 3. Keep the camera looking directly at the player
        mainCamera.transform.LookAt(transform.position);
    }
}