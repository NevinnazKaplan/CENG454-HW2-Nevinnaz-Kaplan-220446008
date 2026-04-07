// FlightController.cs
// CENG 454 – HW2
// Author: Nevinnaz Kaplan | Student ID: 220446008

using UnityEngine;
using UnityEngine.InputSystem;

public class FlightController : MonoBehaviour
{
    // public
    public float flySpeed = 15f;
    public float turnSpeed = 45f;

    private Rigidbody myRb;

    void Start()
    {
        // Rigidbody settings
        myRb = GetComponent<Rigidbody>();

        if (myRb != null)
        {
            myRb.useGravity = false; // No gravity
            myRb.freezeRotation = true; // Disable physics-based rotation
        }
    }

    void Update()
    {
        // Unity 6 Input System control
        var currentKey = Keyboard.current;
        if (currentKey == null) return;

        // Checking inputs
        float pitchVal = 0;
        float yawVal = 0;
        float rollVal = 0;
        float moveForward = 0;

        // Pitch - up down arrow
        if (currentKey.upArrowKey.isPressed) pitchVal = 1;
        if (currentKey.downArrowKey.isPressed) pitchVal = -1;

        // Yaw - right left arrow
        if (currentKey.rightArrowKey.isPressed) yawVal = 1;
        if (currentKey.leftArrowKey.isPressed) yawVal = -1;

        // Roll - Q E Keys
        if (currentKey.qKey.isPressed) rollVal = 1;
        if (currentKey.eKey.isPressed) rollVal = -1;

        // Thrust - space
        if (currentKey.spaceKey.isPressed) moveForward = 1;

        // --- MOVEMENT ---
        transform.Rotate(Vector3.right * pitchVal * turnSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up * yawVal * turnSpeed * Time.deltaTime);
        transform.Rotate(Vector3.forward * rollVal * turnSpeed * Time.deltaTime);

        transform.Translate(Vector3.forward * moveForward * flySpeed * Time.deltaTime);
    }

    // --- HW2: LANDING LOGIC ---
    private void OnTriggerEnter(Collider other)
    {
        // 1. Check for the specific Landing Runway (Success)
        if (other.CompareTag("LandingRunway"))
        {
            Debug.Log("SUCCESS: Safe Landing on the Landing Runway!");
        }
        // 2. Check for the Danger Zone (Game Over)
        else if (other.CompareTag("DangerZone"))
        {
            Debug.Log("GAME OVER: You crashed into the Red Zone!");
        }
        // Note: The general 'Runway' tag is ignored here, so no message will show.
    }
}