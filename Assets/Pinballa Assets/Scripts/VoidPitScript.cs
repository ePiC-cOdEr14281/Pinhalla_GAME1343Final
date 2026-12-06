using UnityEngine;

public class VoidPitScript : MonoBehaviour
{
    public GameManager gameManagerRef;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Pit Found: " + other.gameObject.name);

        
        if (other.name.Contains("Pinball"))
        {
            Debug.Log("Ball Gone!");
            Destroy(other.gameObject);
            gameManagerRef.RoundEnd();
        }
    }
    
}
