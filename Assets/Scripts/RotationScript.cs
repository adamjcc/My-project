using UnityEngine;

public class RotationScript : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, 0, 0.2f));
    }
}
