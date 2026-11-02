using UnityEngine;

public class InteractNotification : MonoBehaviour
{
    private Camera playerCamera; //reference to the player's main camera
    
    void Start()
    {
        playerCamera = Camera.main; //find and store the main camera when the game starts
        
    }

    
    void LateUpdate()
    {
        if (playerCamera != null) //make sure the main camera exists before updating the rotation
        { //match the camera's rotation so the interaction text
            transform.rotation = playerCamera.transform.rotation; //always faces the same direction as the player's view.
        }
    }
}
