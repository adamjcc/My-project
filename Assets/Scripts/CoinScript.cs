using UnityEngine;

public class CoinScript : MonoBehaviour, IInteractible
{
    public int score = 5;
    AudioSource audioSource;

    private void Start()
    {
        // Obtain the Audio Source component on game start
        audioSource = GetComponent<AudioSource>();
    }

    public int Interact()
    {
        if (audioSource != null)
        {
            // Play the coin collect sound
            audioSource.Play();
        }

        // Hide coin
        var render = GetComponent<MeshRenderer>();
        render.enabled = false;

        // Destroy object
        //gameObject.SetActive(false);
        //Destroy(gameObject, 1);

        return score;
    }
}
