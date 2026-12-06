using UnityEngine;
using UnityEngine.InputSystem;

public class PinballSpawnLauncher : MonoBehaviour
{
    public GameObject spawnPoint;
    public GameObject pinballPrefab;
    private GameObject currentBall;
    private Rigidbody pinball_rb;
    public float launchPower = 1000f;
    private Vector3 launchDirection;


    void Start()
    {
        launchDirection = spawnPoint.transform.forward;
    }
    

    // Update is called once per frame
    void Update()
    {

    }

    public void SpawnBall()
    {
        currentBall = Instantiate(pinballPrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
        Debug.Log("Spawned Ball: " + currentBall.name);
        pinball_rb = currentBall.GetComponent<Rigidbody>();
        if (pinball_rb)
        {
            Debug.Log("Rigidbody Found!");
            pinball_rb.AddForce(launchDirection * launchPower);
        }
        else
        {
            Debug.Log("Rigidbody Not Found!");
        }
        
    }
}
