using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float rotationSpeed = 7f;

    private CinemachineFreeLook cam;
    private Transform orientation;
    private Transform player;
    private Transform playerVisuals;
    private Vector3 inputDir;
    private float horizontalInput;
    private float verticalInput;

    private void Start()
    {
        orientation = GameObject.Find("Player Orientation").transform;
        player = GameObject.Find("Player").transform;
        playerVisuals = GameObject.Find("Player Visuals").transform;
        cam = GetComponent<CinemachineFreeLook>();
        cam.Follow = player.transform;
        cam.LookAt = player.transform;
    }
    private void Update()
    {
        RotateOrientation();
        RotatePlayerGFX();
    }

    private void RotateOrientation()
    {
        Vector3 viewDir = player.position - new Vector3(transform.position.x, player.position.y, transform.position.z);
        orientation.forward = viewDir.normalized;
    }
    private void RotatePlayerGFX()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        inputDir = orientation.forward * verticalInput + orientation.right * horizontalInput;

        if (inputDir != Vector3.zero)
            playerVisuals.forward = Vector3.Slerp(playerVisuals.forward, inputDir.normalized, Time.deltaTime * rotationSpeed);
    }
}
