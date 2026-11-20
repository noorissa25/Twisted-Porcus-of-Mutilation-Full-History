using UnityEngine;
using UnityEngine.InputSystem;

public class PuzzleChestRotation : MonoBehaviour
{
    public float rotationSpeed = 0.3f; //controls the speed of the chest rotation
    
    void Update()
    {
        if (Mouse.current == null) //check if the mouse is available
        {
            return;
        }

        if (Mouse.current.leftButton.isPressed) //if player is holding left mouse button
        {
            Vector2 mouseMovement = Mouse.current.delta.ReadValue(); //get how much the mouse moved
            transform.Rotate(-mouseMovement.y * rotationSpeed, -mouseMovement.x * rotationSpeed, 0f, Space.World); //up, down, left, right, no z axis roation, world coords
        }
    }
    
}
