using UnityEngine;

public class DoorScript : MonoBehaviour, IInteractible
{
    public Vector3 rotateAmount = new Vector3(0, 90, 0);
    bool isOpen = false;

    public int Interact()
    {
        if (!isOpen) 
            transform.Rotate(rotateAmount);
        else 
            transform.Rotate(rotateAmount * -1);

        isOpen = !isOpen;

        return 0;
    }
}
