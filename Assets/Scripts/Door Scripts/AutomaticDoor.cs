using UnityEngine;
using UnityEngine.InputSystem;

public class AutomaticDoor : MonoBehaviour
{
    public Animator doorAnimator;
    public bool isLocked = false;
    private bool playerNearby = false; //is the player near the door
    private static GameObject shareDoorCanvas; //e to interact prompt
    [Header("Door Sound Effects")]
    [SerializeField] private AudioSource doorCreakAudio; //sound played when the door opens

    private void Awake()
    {
        if (shareDoorCanvas == null)
        {
            GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
            foreach(GameObject obj in allObjects)
            {
                if (obj.name == "DoorInteractionCanvas" && obj.scene.IsValid())
                {
                    shareDoorCanvas = obj;
                    break;
                }
            }
        }
    }
    private void Update()
    {
        if (playerNearby && !isLocked && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            bool isOpen = doorAnimator.GetBool("IsOpen");
            doorAnimator.SetBool("IsOpen", !isOpen); //toggle door open/closed
            if (doorCreakAudio != null)
            {
                doorCreakAudio.Play(); //play door sound
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // doorAnimator.SetBool("IsOpen", true); //open door anim
            // if (doorCreakAudio != null) //play creaking sound when door opens
            // {
            //     doorCreakAudio.Play();
            // }
            playerNearby = true;
            if (!isLocked && shareDoorCanvas != null)
            {
                shareDoorCanvas.SetActive(true); //show prompt
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // doorAnimator.SetBool("IsOpen", false); //close door anim
            // if (doorCreakAudio != null) //play creaking sound when door closes
            // {
            //     doorCreakAudio.Play();
            // }
            playerNearby = false;
            if (shareDoorCanvas != null)
            {
                shareDoorCanvas.SetActive(false); // hide prompt
            }
        }
    }
}
