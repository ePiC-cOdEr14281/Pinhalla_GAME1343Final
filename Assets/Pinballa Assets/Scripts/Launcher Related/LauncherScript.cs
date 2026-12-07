using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class LauncherScript : MonoBehaviour
{
    //GameObject References
    public GameManager gameManagerRef;
    public GameObject launcherPad;
    public GameObject pinballDecoy;
    public GameObject ballSpawner;

    public GameObject ballCheckBox;

    //Launch Pad Variables
    private Transform launchPad_TF;
    private float maxPadDistance_Z = 1.3f; //how far back the launchpad pulls back in the Z direction
    //private float maxPadDistance_Y = -0.45f; //how far back the launchpad pulls back in the Y direction
    private Vector3 padStartingPosition;
    private float padCurrentPosition_Z;
    private float padCurrentPosition_Y;

    private PinballSpawnLauncher spawnLauncher;
    public RawImage powerMeter;
    private RectTransform powerMeter_RT;
    private float powerMeterMinSize = -720f;
    private float powerMeterMaxSize = -575f;
    private float currentMeterSize;
    public float meterIncrement = 60f;

    public float windTime = 0.25f;
    public float powerIncrement = 100f;
    public float currentPower = 0f;
    public float maxLaunchPower = 9000f;

    float top;

    public bool spaceBar = false;
    public bool canLaunch = false;


    private enum LauncherState { Idle, Winding, Resetting };
    private LauncherState currentState = LauncherState.Idle;

    void Start()
    {
        //Setting up references to the launchpad and power meter
        powerMeter_RT = powerMeter.GetComponent<RectTransform>();
        launchPad_TF = launcherPad.GetComponent<Transform>();
        spawnLauncher = ballSpawner.GetComponent<PinballSpawnLauncher>();

        top = powerMeterMinSize;
        //Set the power meter to the starting size; invisible when the game starts
        powerMeter_RT.offsetMax = new Vector2(powerMeter_RT.offsetMax.x, top);

        //Set the launch pad to the starting position
        padStartingPosition = new Vector3(launchPad_TF.localPosition.x, launchPad_TF.localPosition.y, launchPad_TF.localPosition.z);
        padCurrentPosition_Z = padStartingPosition.z;
        padCurrentPosition_Y = padStartingPosition.y;
        launchPad_TF.localPosition = padStartingPosition;
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();

        //state management
        switch (currentState)
        {
            case LauncherState.Idle:

                if (spaceBar)
                {
                    currentState = LauncherState.Winding;
                    Debug.Log("Current Launcher State: " + currentState);
                }
                else
                {
                    currentMeterSize = powerMeterMinSize;
                    powerMeter_RT.offsetMax = new Vector2(powerMeter_RT.offsetMax.x, currentMeterSize);
                }
                break;


            case LauncherState.Winding:

                if (spaceBar)
                {
                    WindUp();
                }
                else
                {
                    currentMeterSize = powerMeterMinSize;
                    powerMeter_RT.offsetMax = new Vector2(powerMeter_RT.offsetMax.x, currentMeterSize);
                    currentState = LauncherState.Resetting;
                }
                Debug.Log("Current Launcher State: " + currentState);
                break;


            case LauncherState.Resetting:

                ResetLauncher();
                Debug.Log("Current Launcher State: " + currentState);
                break;



        }


    }

    void GetInput()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null)
        {
            return;
        }

        spaceBar = kb.spaceKey.isPressed;
    }

    void LaunchBall(float power)
    {
        spawnLauncher.SpawnBallLaunch(power);
        Debug.Log("Ball Launched!");
    }

    void WindUp()
    {
        //Power Meter Logic
        currentMeterSize += meterIncrement * Time.deltaTime;
        if (currentMeterSize > powerMeterMaxSize)
        {
            currentMeterSize = powerMeterMaxSize;
        }
        powerMeter_RT.offsetMax = new Vector2(powerMeter_RT.offsetMax.x, currentMeterSize);

        //Launch Pad Logic
        padCurrentPosition_Z -= 1f * windTime * Time.deltaTime;
        padCurrentPosition_Z = Mathf.Max(padCurrentPosition_Z, maxPadDistance_Z);
        launchPad_TF.localPosition = new Vector3(launchPad_TF.localPosition.x, padCurrentPosition_Y, padCurrentPosition_Z);

        if (canLaunch)
        {
            currentPower += powerIncrement * Time.deltaTime;
            if (currentPower > maxLaunchPower)
            {
                currentPower = maxLaunchPower;
            }
        }

    }



    void ResetLauncher()
    {
        //Power Meter Logic Reverse
        currentMeterSize = powerMeterMinSize;
        powerMeter_RT.offsetMax = new Vector2(powerMeter_RT.offsetMax.x, currentMeterSize);

        //Launch Pad Logic Reverse
        padCurrentPosition_Z = Mathf.MoveTowards(padCurrentPosition_Z, padStartingPosition.z, windTime * 8 * Time.deltaTime);
        launchPad_TF.localPosition = new Vector3(launchPad_TF.localPosition.x, padCurrentPosition_Y, padCurrentPosition_Z);


        //When reset, checks to see if the launcher needs to launch the ball AND if there is any power charged up. If so, it launches and resets the respecive variables.
        if (padCurrentPosition_Z == padStartingPosition.z)
        {
            if (canLaunch && currentPower > 0f)
            {
                LaunchBall(currentPower);
                SetLaunch(false);
            }
            currentPower = 0f;
            pinballDecoy.SetActive(false);
            currentState = LauncherState.Idle;
        }
    }

    public void SetLaunch(bool active)
    {
        canLaunch = active;
    }
}
