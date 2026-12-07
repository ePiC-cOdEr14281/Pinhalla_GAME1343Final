using UnityEngine;

public class VoidPitScript : MonoBehaviour
{
    public GameManager gameManagerRef;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Pit Found: " + other.gameObject.name);
        PinballScript pb = other.gameObject.GetComponent<PinballScript>();
        if (pb)
        {
            Debug.Log("Ball Gone!");
            Destroy(other.gameObject);
            gameManagerRef.RoundEnd();
        }
    }
    
}
