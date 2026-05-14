using UnityEngine;

public class CoinScript : MonoBehaviour, IInteractible
{
    public int score = 5;

    public int Interact()
    {
        Destroy(gameObject);
        return score;
    }
}
