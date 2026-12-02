using UnityEngine;

public class PaddleBouncer : MonoBehaviour
{

    public GameObject flipperControl;

    private FlipperScript fs;

    public float bouncePower;

    void Start()
    {
        fs = flipperControl.GetComponent<FlipperScript>();
    }


    
    void OnTriggerEnter(Collider other) //Idk yet
    {
        
        PinballScript pb = other.gameObject.GetComponent<PinballScript>();
        if (!pb)
        {
            return;
        }

        if (fs.left)
        {
            Vector3 direction = other.gameObject.transform.position - gameObject.transform.position;
            pb.Bounce(bouncePower * Vector3.forward + direction.normalized);
        }
        if (fs.right)
        {
            Vector3 direction = other.gameObject.transform.position - gameObject.transform.position;
            pb.Bounce(bouncePower * Vector3.forward + direction.normalized);
        }
    }
    

    /*
    void OnTriggerStay(Collider other)
    {
        float tickRate = 0.5f;
        float nextTick = 0f;
         
        PinballScript pb = other.gameObject.GetComponent<PinballScript>();
        if (!pb)
        {
            return;
        }
        if (fs.left && Time.time >= nextTick)
        {
            nextTick = Time.time + tickRate;

            //My logic after delay
            Vector3 direction = other.gameObject.transform.position - gameObject.transform.position;
            pb.Bounce(bouncePower * Vector3.forward + direction.normalized);
        }
        if (fs.right && Time.time >= nextTick)
        {
            nextTick = Time.time + tickRate;

            Vector3 direction = other.gameObject.transform.position - gameObject.transform.position;
            pb.Bounce(bouncePower * Vector3.forward + direction.normalized);
        }
    } */
}
