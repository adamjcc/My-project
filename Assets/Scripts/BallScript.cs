using UnityEngine;

public class BallScript : MonoBehaviour, IInteractible
{
    public int Interact()
    {
        Debug.Log("You hit the ball!");
        var rb = gameObject.GetComponent<Rigidbody>();
        rb.AddForce((transform.forward * 50f) + new Vector3(0, 50, 0));

        return 0;
    }
}
