using UnityEngine;

public class GoalPostScript : MonoBehaviour
{
    [SerializeField] private PlayerScript playerScript;
    [SerializeField] private int scoreAmount = 10;

    private void OnTriggerEnter(Collider other)
    {
        var ball = other.gameObject.GetComponent<BallScript>();
        if (ball != null)
        {
            playerScript.AddScore(scoreAmount);
        }
    }
}
