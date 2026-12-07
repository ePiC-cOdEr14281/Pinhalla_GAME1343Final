using UnityEngine;

public class BumperScript : MonoBehaviour
{
    public float bouncePower = 750;
    public int scoreValue = 100;
    public int scoreMultiplier = 10;
    public bool multActive = false;
    public GameManager gameManagerRef;

    private void OnTriggerStay(Collider other)
    {
        PinballScript pb = other.GetComponent<PinballScript>();
        if(pb)
        {
            Debug.Log(this.gameObject.name + " Detected: " + other.gameObject.name);
            Vector3 direction = other.gameObject.transform.position - gameObject.transform.position;
            Debug.Log("Bounce Force Applied: " + bouncePower * direction.normalized);
            pb.Bounce(bouncePower * direction.normalized);
            if (multActive)
            {
                gameManagerRef.UpdateRoundScore(scoreValue * scoreMultiplier);
            }
            gameManagerRef.UpdateRoundScore(scoreValue);
        }
        else
        {
            Debug.Log("No Pinball Detected!");
        }
    }
    
    
    void SetMult(bool active)
    {
        multActive = active;
    }
}
