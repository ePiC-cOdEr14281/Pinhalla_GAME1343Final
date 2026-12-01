using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class LauncherScript : MonoBehaviour
{
    

    public GameObject launcherPad;

    public RawImage powerMeter;
    public RectTransform rt;
    private float powerMeterMinSize = -720f;
    private float powerMeterMaxSize = -575f;
    private float currentMeterSize;

    float top;

    public bool spaceBar = false;

    void Start()
    {
        
        rt = powerMeter.GetComponent<RectTransform>();

        top = powerMeterMinSize;
        Debug.Log("Top: " + top);

        Debug.Log("Current Power Bar Size: " + rt.offsetMax);
        //Set the power meter to the starting size; invisible when the game starts
        rt.offsetMax = new Vector2(rt.offsetMax.x, top);
        //currentMeterSize = rt.offsetMax.y;
        Debug.Log("Starting size: " + rt.offsetMax.y);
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
            currentMeterSize++;
            if (currentMeterSize > powerMeterMaxSize)
            {
                currentMeterSize = powerMeterMaxSize;
            }
            rt.offsetMax = new Vector2(rt.offsetMax.x, currentMeterSize);
        }
        else
        {
            currentMeterSize = powerMeterMinSize;
            rt.offsetMax = new Vector2(rt.offsetMax.x, currentMeterSize);
        }
        
    }
}
