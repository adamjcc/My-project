using UnityEngine;
using UnityEngine.AI;

public class ChaserScript : MonoBehaviour
{
    private NavMeshAgent myAgent;
    [SerializeField] private GameObject player;

    private bool followPlayer = false;
    private Vector3 originalPosition;

    void Awake()
    {
        myAgent = GetComponent<NavMeshAgent>();
        originalPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (followPlayer == true)
        {
            var targetPosition = player.transform;
            myAgent.SetDestination(targetPosition.position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            followPlayer = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player)
        {
            followPlayer = false;
            GoOriginalPosition();
        }
    }

    private void GoOriginalPosition()
    {
        myAgent.SetDestination(originalPosition);
    }
}
