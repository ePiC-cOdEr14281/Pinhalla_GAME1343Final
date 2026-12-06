using UnityEngine;

public class BumperScript : MonoBehaviour
{
    public float bouncePower = 1000;
    public int scoreValue = 100;
    public int scoreMultiplier = 10;
    public bool multActive = false;
    public GameManager gameManagerRef;

    private void OnTriggerEnter(Collider other)
    {
        PinballScript pb = other.GetComponent<PinballScript>();
        if(pb)
        {
            Vector3 direction = other.gameObject.transform.position - gameObject.transform.position;
            pb.Bounce(bouncePower * direction.normalized);
            if (multActive)
            {
                gameManagerRef.UpdateRoundScore(scoreValue * scoreMultiplier);
            }
            gameManagerRef.UpdateRoundScore(scoreValue);
        }
    }
    
    
    void SetMult(bool active)
    {
        multActive = active;
    }
}
