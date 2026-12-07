using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class FlipperScript : MonoBehaviour
{
    public GameObject leftFlipper;
    public GameObject rightFlipper1;
    public GameObject rightFlipper2;

    public GameObject leftPivot;
    public GameObject rightPivot1;
    public GameObject rightPivot2;

    Quaternion leftStartingRotation;
    Quaternion rightStartingRotation;

    public float flipRotationRate = 500.0f;
    

    //Input Variables
    public bool left = false; //F Key X-
    public bool right = false; //J Key X+

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftStartingRotation = leftFlipper.transform.rotation;
        rightStartingRotation = rightFlipper1.transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();

        float l_horizontal = 0, r_horizontal = 0;
        leftFlipper.transform.GetChild(0).GetComponent<PaddleBouncer>().bouncerActive = left;
        rightFlipper1.transform.GetChild(0).GetComponent<PaddleBouncer>().bouncerActive = right;
        rightFlipper2.transform.GetChild(0).GetComponent<PaddleBouncer>().bouncerActive = right;

        if (left)
        {
            l_horizontal = -1;
        }
        if (right)
        {
            r_horizontal = 1;
        }

        RotateFlipper(l_horizontal, r_horizontal);
    }

    void GetInput()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null)
        {
            return;
        }

        left = kb.fKey.isPressed;
        right = kb.jKey.isPressed;
    }

    void RotateFlipper(float leftValue, float rightValue)
    {
        if (leftValue < 0)
        {
            //Rotates the Left Flipper in the Up direction
            leftPivot.transform.rotation = Quaternion.RotateTowards(leftPivot.transform.rotation, leftStartingRotation * Quaternion.Euler(0, -25, 0), flipRotationRate * Time.deltaTime);
        }
        if (rightValue > 0)
        {
            //Rotates the Right Flipper in the Up direction
            rightPivot1.transform.rotation = Quaternion.RotateTowards(rightPivot1.transform.rotation, rightStartingRotation * Quaternion.Euler(0, 25, 0), flipRotationRate * Time.deltaTime);
            rightPivot2.transform.rotation = Quaternion.RotateTowards(rightPivot2.transform.rotation, rightStartingRotation * Quaternion.Euler(0, 25, 0), flipRotationRate * Time.deltaTime);
        }
        if (leftValue == 0)
        {
            //Resets the Flippers to their starting rotation
            leftPivot.transform.rotation = Quaternion.RotateTowards(leftPivot.transform.rotation, leftStartingRotation, flipRotationRate * Time.deltaTime);
        }
        if  (rightValue == 0)
        {
            rightPivot1.transform.rotation = Quaternion.RotateTowards(rightPivot1.transform.rotation, rightStartingRotation, flipRotationRate * Time.deltaTime);
            rightPivot2.transform.rotation = Quaternion.RotateTowards(rightPivot2.transform.rotation, rightStartingRotation, flipRotationRate * Time.deltaTime);
        }

    }

}
