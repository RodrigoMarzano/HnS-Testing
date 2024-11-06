using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform orientation;
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerGFX;
    [SerializeField] private Rigidbody rb;

    [Header("Attributes")]
    [SerializeField] private float rotationSpeed;

    private Vector3 inputDir;
    private float horizontalInput;
    private float verticalInput;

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
            playerGFX.forward = Vector3.Slerp(playerGFX.forward, inputDir.normalized, Time.deltaTime * rotationSpeed);
    }
}
