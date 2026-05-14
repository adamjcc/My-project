using UnityEngine;

public class MyFirstScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // print(transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        // Rotate by 0.1f every frame on the Y axis of the world
        transform.Rotate(0f, 0.1f, 0f, Space.World);

        // Move upwards by 0.01f every frame
        transform.position = new Vector3
        (
            transform.position.x,
            transform.position.y + 0.01f,
            transform.position.z
        );

        // // Alternative #1 to moving upwards by 0.01f
        // transform.position.x;

        // Make the object grow larger by 0.1% every frame
        transform.localScale = transform.localScale * 1.001f;

        // How to declare a new variable
        // var x = 1; // This is an integer
        var v2 = new Vector2(0, 0);
        var v3 = new Vector3(0, 0, 0);
        var v4 = new Vector4(0, 0, 0, 0);
    }
}
