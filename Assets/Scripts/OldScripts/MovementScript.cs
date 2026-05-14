using Unity.VisualScripting;
using UnityEngine;

public class MovementScript : MonoBehaviour
{
    //float xAngle = Mathf.Sin(Time.time) * 90;
    //float xDist = Mathf.Sin(Time.time) * 5;
    float max = 5.0f;
    float speed = 0.1f;
    float rotate = 3f;

    // Update is called once per frame
    void Update()
    {
        //transform.Rotate(xAngle, transform.rotation.y, transform.rotation.z);
        //transform.position = new Vector3(xDist, transform.position.y, transform.position.z);

        // Rotate by 0.1f every frame on the Y axis of the world
        transform.Rotate(0f, rotate, 0f, Space.World);

        transform.position = new Vector3
        (
            transform.position.x + speed,
            transform.position.y,
            transform.position.z
        );

        if ((transform.position.x >= max) || (transform.position.x <= -max))
        {
            speed = speed * -1;
        }
    }
}
