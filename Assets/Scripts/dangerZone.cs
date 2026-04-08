using UnityEngine;
using System.Collections;

public class dangerZone : MonoBehaviour
{
    [SerializeField] private FlightExamManager examManager;
    [SerializeField] private MissileLauncher launcher;
    private Coroutine launchRoutine;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            examManager.hasEnteredZone = true;
            examManager.UpdateStatus("Entered a Dangerous Zone!");

            // Start 5 sec countdown
            launchRoutine = StartCoroutine(LaunchTimer(other.transform));
        }
    }

    private IEnumerator LaunchTimer(Transform playerTransform)
    {
        yield return new WaitForSeconds(5f);
        launcher.Launch(playerTransform);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            examManager.ClearStatus();
            examManager.threatCleared = true; // Player escaped

            if (launchRoutine != null) StopCoroutine(launchRoutine);
            launcher.DestroyActiveMissile(); // Destroy missile after exiting the dangerous zone
        }
    }
}