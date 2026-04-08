using UnityEngine;

public class MissileHoming : MonoBehaviour
{
    private Transform target;
    [SerializeField] private float moveSpeed = 25f;
    [SerializeField] private float turnSpeed = 7f; // Slightly increased for better tracking

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    void Update()
    {
        if (target == null) return;

        // Calculate direction to the plane
        Vector3 direction = (target.position - transform.position).normalized;

        // Smoothly rotate toward that direction
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, turnSpeed * Time.deltaTime);

        // Move forward along its own Z-axis
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    // Detect if the Missile Hit the Plane
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("GAME OVER: Missile Hit the Plane!");

            // Link to Manager to show Game Over on HUD
            FlightExamManager manager = Object.FindFirstObjectByType<FlightExamManager>();
            if (manager != null) manager.UpdateStatus("GAME OVER: Crashed!");

            Destroy(gameObject); // Explode on impact
        }
    }
}