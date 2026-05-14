using UnityEngine;
using UnityEngine.InputSystem;

public class CoinCollisionDetector : MonoBehaviour
{
    int score = 0;

    GameObject currentCoin;

    private void OnTriggerEnter(Collider other)
    {
        // Keep track of selected touched coin
        if (other.gameObject.name.StartsWith("Coin"))
        {
            currentCoin = other.gameObject;
        }

        // Logs if player touches goal (with required score or not)
        if (other.gameObject.name.StartsWith("Goal")) {
            if (score == 3) {
                Debug.Log($"Congratulations, you've got {score} coins. you win!");
            }
            else
            {
                Debug.Log($"Hey, you need 3 coins! You only have {score} coin(s).");
            }
           }
    }

    private void OnTriggerExit(Collider other)
    {
        // If no coin is touched/selected
        if (other.gameObject.name.StartsWith("Coin"))
        {
            currentCoin = null;
        }
    }

    private void OnInteract(InputValue value)
    {
        // When player interacts with coin
        if (currentCoin != null)
        {
            score++;
            Destroy(currentCoin);
            print($"Score: {score}");
        }
    }
}
