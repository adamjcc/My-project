using UnityEngine;

public class GiftBoxScript : MonoBehaviour, IInteractible
{
    [SerializeField] private GameObject spawnedBall;
    private int pressCount = 0;

    public int Interact()
    {
        pressCount += 1;
        if (pressCount != 3)
        {
            Debug.Log($"You HIT the gift box! ({pressCount} / 3 times)");
        }
        else
        {
            Debug.Log($"You DESTROYED gift box! ({pressCount} / 3 times)");
            Destroy(gameObject);
            Instantiate(spawnedBall, transform.position, spawnedBall.transform.rotation);
        }

        return 0;
    }
}
