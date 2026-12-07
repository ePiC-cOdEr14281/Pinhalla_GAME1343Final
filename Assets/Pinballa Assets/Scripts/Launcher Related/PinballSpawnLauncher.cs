using UnityEngine;
using UnityEngine.InputSystem;

public class PinballSpawnLauncher : MonoBehaviour
{
    public LauncherScript launcherScript;
    public GameObject spawnPoint;
    public GameObject pinballPrefab;
    private GameObject currentBall;

    public GameObject ballCheckBox;
    private Rigidbody pinball_rb;
    
    
    private Vector3 launchDirection;

    public bool needsRelaunch = false;


    void Start()
    {
        launchDirection = spawnPoint.transform.forward;
    }
    

    // Update is called once per frame
    void Update()
    {

    }

    public void SpawnBallLaunch(float launchPower)
    {
        currentBall = Instantiate(pinballPrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
        Debug.Log("Spawned Ball: " + currentBall.name);
        pinball_rb = currentBall.GetComponent<Rigidbody>();
        if (pinball_rb)
        {
            Debug.Log("Rigidbody Found!");
            pinball_rb.AddForce(launchDirection * launchPower);
            Debug.Log("Launch Power: " + launchPower);
        }
        else
        {
            Debug.Log("Rigidbody Not Found!");
        }
        
    }

    void OnTriggerEnter(Collider other)
    {

        if (other.gameObject == currentBall && needsRelaunch)
        {
            Debug.Log("Ball Entered Launch Area: " + other.gameObject.name);
            Destroy(currentBall);
            launcherScript.SetLaunch(true);
            launcherScript.pinballDecoy.SetActive(true);
            needsRelaunch = false;
        }
    }
}
