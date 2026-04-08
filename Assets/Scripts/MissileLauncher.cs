using UnityEngine;

public class MissileLauncher : MonoBehaviour
{
    [SerializeField] private GameObject missilePrefab; 
    [SerializeField] private Transform launchPoint;    

    private GameObject activeMissile;

    public void Launch(Transform target)
    {
        if (missilePrefab != null && launchPoint != null)
        {
            // Create the missile and the message
            activeMissile = Instantiate(missilePrefab, launchPoint.position, launchPoint.rotation);

            Debug.Log("Missile spawned and chasing: " + target.name);

            // Tell the missile's Homing script where the plane is
            if (activeMissile.TryGetComponent<MissileHoming>(out var homing))
            {
                homing.SetTarget(target);
            }
        }
        else
        {
            Debug.LogError("Missile Launcher is missing the Prefab or Launch Point in the Inspector!");
        }
    }

    public void DestroyActiveMissile()
    {
        if (activeMissile != null)
        {
            Destroy(activeMissile);
            Debug.Log("Missile Destroyed by Zone Exit.");
        }
    }
}