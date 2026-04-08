// FlightController.cs
// CENG 454 – HW2
// Author: Nevinnaz Kaplan | Student ID: 220446008

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // For resetting the mission on crash

[RequireComponent(typeof(Rigidbody))]
public class FlightController : MonoBehaviour
{
    [Header("Flight Settings")]
    public float flySpeed = 15f;
    public float turnSpeed = 45f;
    public float liftStrength = 5f;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip zoneWarningClip;
    public AudioClip crashClip;
    public AudioClip successClip;

    private Rigidbody myRb;

    void Start()
    {
        myRb = GetComponent<Rigidbody>();

        // Auto-get the AudioSource if you forgot to drag it
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        if (myRb != null)
        {
            myRb.useGravity = true;
            myRb.freezeRotation = true;
            myRb.linearDamping = 1.5f;
            myRb.angularDamping = 0.5f;
            myRb.mass = 1000f;
        }
    }

    void Update()
    {
        var currentKey = Keyboard.current;
        if (currentKey == null) return;

        float pitchVal = 0, yawVal = 0, rollVal = 0, thrustInput = 0;

        if (currentKey.upArrowKey.isPressed) pitchVal = 1;
        if (currentKey.downArrowKey.isPressed) pitchVal = -1;
        if (currentKey.rightArrowKey.isPressed) yawVal = 1;
        if (currentKey.leftArrowKey.isPressed) yawVal = -1;
        if (currentKey.qKey.isPressed) rollVal = 1;
        if (currentKey.eKey.isPressed) rollVal = -1;
        if (currentKey.spaceKey.isPressed) thrustInput = 1;

        transform.Rotate(Vector3.right * pitchVal * turnSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up * yawVal * turnSpeed * Time.deltaTime);
        transform.Rotate(Vector3.forward * rollVal * turnSpeed * Time.deltaTime);

        Vector3 forwardMove = transform.forward * thrustInput * flySpeed;
        float verticalControl = (thrustInput > 0) ? (transform.forward.y * flySpeed) + liftStrength : myRb.linearVelocity.y;

        myRb.linearVelocity = new Vector3(forwardMove.x, verticalControl, forwardMove.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Success Landing 
        if (other.CompareTag("LandingRunway"))
        {
            Debug.Log("SUCCESS: Safe Landing on the Landing Runway!");
            if (successClip && !audioSource.isPlaying) audioSource.PlayOneShot(successClip);
        }
        // Danger Zone Entry 
        else if (other.CompareTag("DangerZone"))
        {
            Debug.Log("Entered a Dangerous Zone!");
            if (zoneWarningClip) audioSource.PlayOneShot(zoneWarningClip);
        }
        // Missile Hit 
        else if (other.CompareTag("Missile"))
        {
            Debug.Log("GAME OVER: Missile Hit the Plane!");
            if (crashClip) audioSource.PlayOneShot(crashClip);

            // Stop movement and reset
            flySpeed = 0;
            Invoke("ResetMission", 2f);
        }
    }

    void ResetMission()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}