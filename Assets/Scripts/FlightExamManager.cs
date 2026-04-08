using UnityEngine;
using TMPro;

public class FlightExamManager : MonoBehaviour
{
    // The HUD text slot
    [SerializeField] private TMP_Text statusText;

    //State tracking for mission logic
    public bool hasEnteredZone = false;
    public bool threatCleared = false;

    public void UpdateStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }

    //Clears the "Entered a Dangerous Zone!" message after exiting
    public void ClearStatus()
    {
        if (statusText != null)
            statusText.text = "";
    }

    //Checks if you did the mission correctly before landing
    public bool IsMissionSuccessful()
    {
        return hasEnteredZone && threatCleared;
    }
}