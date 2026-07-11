using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private GameObject explosionEffect;

    private bool isTouched = false;

    private void OnCollisionEnter(Collision collision)
    {
        PlayerScript player = collision.gameObject.GetComponentInParent<PlayerScript>();

        if (player != null && !isTouched)
        {
            var spawnedObject = Instantiate(objectToSpawn, transform.position + new Vector3(0, 1, 0), transform.rotation);

            isTouched = true;

            Destroy(gameObject);
        }
    }


}
