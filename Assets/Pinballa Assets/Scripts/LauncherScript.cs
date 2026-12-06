using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class LauncherScript : MonoBehaviour
{
    

    public GameObject launcherPad;
    private Transform launchPad_TF;
    private float maxPadDistance_Z = 1.3f; //how far back the launchpad pulls back in the Z direction
    //private float maxPadDistance_Y = -0.45f; //how far back the launchpad pulls back in the Y direction
    private Vector3 padStartingPosition;
    private float padCurrentPosition_Z;
    private float padCurrentPosition_Y;

    public float windTime = 0.25f;

    public RawImage powerMeter;
    public RectTransform powerMeter_RT;
    private float powerMeterMinSize = -720f;
    private float powerMeterMaxSize = -575f;
    private float currentMeterSize;

    float top;

    public bool spaceBar = false;

    void Start()
    {
        
        powerMeter_RT = powerMeter.GetComponent<RectTransform>();
        launchPad_TF = launcherPad.GetComponent<Transform>();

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

        WindUp(spaceBar);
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

    void WindUp(bool isWinding)
    {
        if (isWinding)
        {
            //Power Meter Logic
            currentMeterSize++;
            if (currentMeterSize > powerMeterMaxSize)
            {
                currentMeterSize = powerMeterMaxSize;
            }
            powerMeter_RT.offsetMax = new Vector2(powerMeter_RT.offsetMax.x, currentMeterSize);

            //Launch Pad Logic
            padCurrentPosition_Z -= 1f * windTime * Time.deltaTime;
            //padCurrentPosition_Y -= 0.5f * windTime * Time.deltaTime;
            if (padCurrentPosition_Z < maxPadDistance_Z)
            {
                padCurrentPosition_Z = maxPadDistance_Z;
            }
            
            launchPad_TF.localPosition = new Vector3(launchPad_TF.localPosition.x, padCurrentPosition_Y, padCurrentPosition_Z);
        }
        else
        {
            //Power Meter Logic
            currentMeterSize = powerMeterMinSize;
            powerMeter_RT.offsetMax = new Vector2(powerMeter_RT.offsetMax.x, currentMeterSize);

            //Launch Pad Logic
            padCurrentPosition_Z += 1f * (windTime * 8) * Time.deltaTime;
            //padCurrentPosition_Y += 0.5f * (windTime * 8) * Time.deltaTime;
            if (padCurrentPosition_Z > padStartingPosition.z)
            {
                padCurrentPosition_Z = padStartingPosition.z;
            }
            
            launchPad_TF.localPosition = new Vector3(launchPad_TF.localPosition.x, padCurrentPosition_Y, padCurrentPosition_Z);
        }

    }
}
