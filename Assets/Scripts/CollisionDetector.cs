using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision detected!");

        print($"Collided with: {collision.gameObject.name}");
    }
}
