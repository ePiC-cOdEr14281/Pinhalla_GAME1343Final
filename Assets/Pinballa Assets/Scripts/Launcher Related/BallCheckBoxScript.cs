using UnityEngine;

public class BallCheckBoxScript : MonoBehaviour
{
    public PinballSpawnLauncher launcherSpawn;
    public int numOfChecks = 0;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("BallCheck Found: " + other.gameObject.name);
        PinballScript pb = other.gameObject.GetComponent<PinballScript>();
        if (pb && (numOfChecks % 2 == 0))
        {
            Debug.Log("Ball NeedsRelaunch!");
            launcherSpawn.needsRelaunch = true;
        }
        else
        {
            launcherSpawn.needsRelaunch = false;
        }
        numOfChecks++;
    }
    
}
