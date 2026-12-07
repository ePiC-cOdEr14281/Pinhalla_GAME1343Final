using UnityEngine;

public class PortalScript : MonoBehaviour
{
    public GameObject portalExit;
    public GameManager gameManagerRef;
    public int portalPointBonus = 1000;
    public float portalExitSpeed = 300f;

    void OnTriggerEnter(Collider other)
    {
        PinballScript pb = other.gameObject.GetComponent<PinballScript>();
        if (pb)
        {
            Transform pinball_TF = other.gameObject.transform;
            pinball_TF.transform.position = portalExit.transform.position;
            other.attachedRigidbody.AddForce(portalExit.transform.forward * portalExitSpeed);
            Debug.Log("Portal: \"A\" Used");
            gameManagerRef.UpdateRoundScore(portalPointBonus);
        }
    }
    
}
