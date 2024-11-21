using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Experimental.Rendering;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LayerMask environmnetLayer;
    [SerializeField] private Transform orientation;

    [Header("Attributes")]
    [SerializeField] private float groundDrag;
    public float moveSpeed;

    [Header("Jump Attributes")]
    [SerializeField] private float jumpForce;
    [SerializeField] private float jumpCoolDown;
    [SerializeField] private float airMultiplier;

    [Header("PowerUp Attributes")]
    [SerializeField] private float powerUpSpeedFactor = 1.3f;
    [SerializeField] private float powerUpJumpForceFactor = 1.5f;
    [SerializeField] private float powerUpScaleFactor = 1.75f;
    [SerializeField] private float powerUpTime = 10f;

    [Header("KeyBindings")]
    public KeyCode jumpKey = KeyCode.Space;

 
    //general vars
    private Transform tf;
    [NonSerialized] public Rigidbody rb;
    [NonSerialized] public bool grounded;
    [NonSerialized] public bool playerDied = false;
    [NonSerialized] public BoxCollider playerHitBox;

    //jump vars
    private bool readyToJump = true;
    private bool canJump = false;
    private bool doubleJump = true;
    private bool ableToGroundCheck = true;
    private float timer = 0;

    //movement vars
    [NonSerialized] public Vector2 movement;
    private Vector3 moveDirection;

    //animation vars
    [NonSerialized] public bool isDoubleJumping = false;

    //powerUp vars
    private bool poweredUp = false;

    //debug vars
    private float debugTime = 0;

    private void Start()
    {
        playerHitBox = GetComponentInChildren<BoxCollider>();
        rb = GetComponent<Rigidbody>();
        tf = GetComponent<Transform>();
        rb.freezeRotation = true;
    }
    private void Update()
    {
        GroundCheck();
        ResetDoubleJump();
        Inputs();
        SpeedControl();
        JumpSpeedControl();
        //DisplayDebug();
    }
    private void FixedUpdate()
    {
        if (!playerDied)
        MovePlayer();
    }
    #region General
    private void GroundCheck()
    {
        if (ableToGroundCheck)
        {
            if (Grounded())
            {
                grounded = true;
            } else grounded = false;
            if (grounded)
                rb.drag = groundDrag;
            else rb.drag = 0;
        }
    }
    private IEnumerator GroundReset()
    {
        ableToGroundCheck = false;
        yield return new WaitForSeconds(.1f);
        ableToGroundCheck = true;
    }
    private bool Grounded()
    {
        if (Physics.Raycast(transform.position + Vector3.up * .1f, Vector3.down, 0.2f, environmnetLayer)) return true;
        if (Physics.Raycast(transform.position + Vector3.up * .1f + new Vector3(0, 0, playerHitBox.size.z), Vector3.down, 0.2f, environmnetLayer)) return true;
        if (Physics.Raycast(transform.position + Vector3.up * .1f + new Vector3(playerHitBox.size.x, 0, playerHitBox.size.z), Vector3.down, 0.2f, environmnetLayer)) return true;
        if (Physics.Raycast(transform.position + Vector3.up * .1f + new Vector3(playerHitBox.size.x, 0, 0), Vector3.down, 0.2f, environmnetLayer)) return true;
        if (Physics.Raycast(transform.position + Vector3.up * .1f + new Vector3(playerHitBox.size.x, 0, -playerHitBox.size.z), Vector3.down, 0.2f, environmnetLayer)) return true;
        if (Physics.Raycast(transform.position + Vector3.up * .1f + new Vector3(0, 0, -playerHitBox.size.z), Vector3.down, 0.2f, environmnetLayer)) return true;
        if (Physics.Raycast(transform.position + Vector3.up * .1f + new Vector3(-playerHitBox.size.x, 0, -playerHitBox.size.z), Vector3.down, 0.2f, environmnetLayer)) return true;
        if (Physics.Raycast(transform.position + Vector3.up * .1f + new Vector3(-playerHitBox.size.x, 0, 0), Vector3.down, 0.2f, environmnetLayer)) return true;
        if (Physics.Raycast(transform.position + Vector3.up * .1f + new Vector3(-playerHitBox.size.x, 0, playerHitBox.size.z), Vector3.down, 0.2f, environmnetLayer)) return true;
        else return false;
    } 
    private void Inputs()
    {
        movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetKeyDown(jumpKey))
        {  
            if (readyToJump && grounded && canJump)
            {
                StartCoroutine(GroundReset());
                Jump();
                readyToJump = false;
                Invoke(nameof(ResetJump), jumpCoolDown);
            }
            else if (doubleJump)
            {
                Jump();
                isDoubleJumping = true;
                doubleJump = false;
            }
        }
    }
    #endregion
    #region Jump
    private void Jump()
    {
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if (!poweredUp)
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        else
        rb.AddForce(jumpForce * powerUpJumpForceFactor * transform.up, ForceMode.Impulse);
    }
    private void ResetJump()
    {
        readyToJump = true;
    }
    private void ResetDoubleJump()
    {
        if (grounded)
        {
            doubleJump = true;
            isDoubleJumping = false;
        }
    }
    private void JumpSpeedControl()
    {
        timer += 1;
        if (grounded && timer < 5)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            canJump = false;
        }
        else if (!grounded)
        {
            timer = 0f;
        }
        else if (grounded)
        {
            canJump = true;
        }
    }
    #endregion
    #region Movement
    private void MovePlayer()
    {   
        moveDirection = orientation.forward * movement.y + orientation.right * movement.x;
        if (grounded && poweredUp)
            rb.AddForce(10f * moveSpeed * powerUpSpeedFactor * moveDirection.normalized, ForceMode.Force);
        else if (grounded)
            rb.AddForce(10f * moveSpeed * moveDirection.normalized, ForceMode.Force);
        else if (!grounded && poweredUp)
            rb.AddForce(10f * airMultiplier * moveSpeed * powerUpSpeedFactor * moveDirection.normalized, ForceMode.Force);
        else if (!grounded)
            rb.AddForce(10f * airMultiplier * moveSpeed * moveDirection.normalized, ForceMode.Force);
    }
    private void SpeedControl()
    {
        Vector3 flatVel = new(rb.velocity.x, 0f, rb.velocity.z);
        Vector3 jumpVel = new(0f, rb.velocity.y, 0f);
        float jumpLimit = jumpForce * .7f;
        if (!poweredUp && flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
        else if (flatVel.magnitude > moveSpeed * powerUpSpeedFactor)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed * powerUpSpeedFactor;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
        if (!poweredUp && jumpVel.y > jumpLimit)
        {
            Vector3 limitedVel = jumpVel.normalized * jumpLimit;
            rb.velocity = new Vector3(rb.velocity.x,limitedVel.y,rb.velocity.z);
        }
        else if (jumpVel.y > jumpLimit * powerUpJumpForceFactor)
        {
            Vector3 limitedVel = jumpVel.normalized * jumpLimit * powerUpJumpForceFactor;
            rb.velocity = new Vector3(rb.velocity.x,limitedVel.y,rb.velocity.z);
        }
    }
    #endregion
    #region PowerUp
    private IEnumerator PowerUp()
    {
        poweredUp = true;
        Vector3 originalScale = tf.localScale;
        tf.localScale = new Vector3(tf.localScale.x * powerUpScaleFactor, tf.localScale.y * powerUpScaleFactor, tf.localScale.z * powerUpScaleFactor);
        yield return new WaitForSeconds(powerUpTime);
        ResetValues(originalScale);
    }
    private void ResetValues(Vector3 _originalScale)
    {
        poweredUp = false;
        tf.localScale = new Vector3(_originalScale.x, _originalScale.y, _originalScale.z);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PowerUp"))
        {
            if (!poweredUp)
            {
                other.gameObject.SetActive(false);
                StartCoroutine(PowerUp());
            }
        }
    }
    #endregion
    private void DisplayDebug()
    {

        debugTime += Time.deltaTime;
        //Debug.Log("size"+ playerHitBox.size);
        //Debug.Log("Grounded "+grounded);
        //if (doubleJump) Debug.Log("si");
        //Vector3 jumpVel = new(0f, rb.velocity.y, 0f);
        //Vector3 flatVel = new(rb.velocity.x, 0f, rb.velocity.z);
        //Debug.Log("vector    " + rb.velocity);
        //Debug.Log("flatvel    " + flatVel.magnitude);
        //Debug.Log("jumpVel    " + jumpVel.y);
        //Debug.Log("vectormag    " + rb.velocity.magnitude);
        //Debug.Log(horizontalInput);
        //Debug.Log(verticalInput);
        debugTime = 0;
    }
}