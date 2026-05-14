using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    int totalScore = 0;

    GameObject lastTrigger;

    private void OnTriggerEnter(Collider other)
    {
        // Keep track of selected touched object
        if ((other.gameObject.name.StartsWith("Coin")) || (other.gameObject.name.StartsWith("Door")))
        {
            lastTrigger = other.gameObject;
        }

        // Logs if player touches goal (with required score or not)
        if (other.gameObject.name.StartsWith("Goal"))
        {
            if (totalScore == 3)
            {
                Debug.Log($"Congratulations, you've got {totalScore} coins. you win!");
            }
            else
            {
                Debug.Log($"Hey, you need 3 coins! You only have {totalScore} coin(s).");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // If no coin/door is touched/selected
        if (lastTrigger != null)
        {
            lastTrigger = null;
        }
    }

    private void OnInteract(InputValue value)
    {
        // When player interacts with coin/door
        if (lastTrigger != null)
        {
            // Attempting to get CoinScript from the lastTrigger GameObject (NOW using an interactible)
            var interactible = lastTrigger.GetComponent<IInteractible>();
            if (interactible != null)
            {
                totalScore += interactible.Interact();
                Debug.Log($"Total score: {totalScore}");
            }

            //if (coinScript != null)
            //{
            //    totalScore += coinScript.score;
            //    Debug.Log($"Score: {totalScore}");
            //    coinScript.Collect();
            //}

            //// Attempting to get CoinScript from the lastTrigger GameObject
            //var doorScript = lastTrigger.GetComponent<DoorScript>();
            //if (doorScript != null)
            //{
            //    doorScript.Interact();
            //}
        }
        else
        {
            Debug.Log("Nothing to interact with!");
        }
    }
}
