using UnityEngine;
using MagiciansForHire.Items;
using UnityEngine.InputSystem;
using System.Collections;

public class DoorLockSystem : MonoBehaviour
{
    public AutomaticDoor targetDoor; //references to the door being locked
    public GameObject lockVisuals; //references to chain and lock
    public string requiredKeyName = "CafeteriaKey"; //name of key for that named door
    public NotificationUI notificationUI; //reference to the notification system
    [Header("Lock Sound Effects")]
    [SerializeField] private AudioSource chainRattleAudio; //sound played when attempting to unlock without the required key
    [Header("Interaction Prompt")]
    [SerializeField] private GameObject interactionPrompt; //World-space [K] Interact popup

    private bool isUnlocked = false; //door has been unlocked
    public bool IsUnlocked => isUnlocked;
    [Header("Door Unlock Settings")]
    public bool unlockDoorDirectly = true;
    private bool playerNearby = false; //player is near to interact

    private void Start()
    {
        if (interactionPrompt != null)
        { //hide the interaction prompt until the player approaches the lock.
            interactionPrompt.SetActive(false);
        }
    }
    private void Update()
    {
        if (playerNearby && !isUnlocked && Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        { //player uses key k when they are nearby the door to unlock it
            if (KeyPickup.HasKey(requiredKeyName)) //is it the required key
            {
                UnlockDoor();
            }
            else 
            {
                if (chainRattleAudio != null) //play the sound when unlocking without right key
                {
                    StopCoroutine(nameof(PlayChainRattle));
                    StartCoroutine(PlayChainRattle());
                }
                string keyDisplayName = requiredKeyName.Replace("Key", " Key");
                notificationUI.ShowNotification("You need the " + keyDisplayName + " to unlock this area.");
                // Debug.Log("You need the " + requiredKeyName + "."); //when key is missing
            }
        }
    }

    private IEnumerator PlayChainRattle()
    {
        chainRattleAudio.Stop(); //restart the chain sound from the beginning
        chainRattleAudio.Play();
        yield return new WaitForSeconds(2f); //Allow only the frist 2 seconds to play because the clip 20secs
        chainRattleAudio.Stop(); //stop after 2 secs
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) //when player enters the lock's interaction area
        {
            playerNearby = true;
            if (!isUnlocked && interactionPrompt != null) //show [K] Interact when the player approaches the lock
            {
                interactionPrompt.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) //stop allowinginteraction when the player leaves the area
        {
            playerNearby = false;
            if (interactionPrompt != null) //hide the prompt when the player leaves the interaction area
            {
                interactionPrompt.SetActive(false);
            }
        }
    }

    private void UnlockDoor()
    {
        isUnlocked = true; //door is unlocked so it cannot be unlocked again
        if (interactionPrompt != null) //hide [K] once the door has been unlocked
        {
            interactionPrompt.SetActive(false);
        }
        if (unlockDoorDirectly)
        {
        targetDoor.isLocked = false; //disable the door's locked state
        }
        //cafeteriaDoor.doorAnimator.SetBool("IsOpen", true);

        StartCoroutine(HideLockVisuals()); //start the chain and lock remove animation 
        string areaName = requiredKeyName.Replace("Key", "");
        notificationUI.ShowNotification(areaName + " unlocked!");
        // Debug.Log(requiredKeyName + " door unlocked!");
    }

    private IEnumerator HideLockVisuals()
    {
        Vector3 originalScale = lockVisuals.transform.localScale; //store the orginal size of the chain and lock
        float duration = 3f; //shrinking animation for 3 seconds
        float elapsed = 0f;

        while (elapsed < duration) //shrink the chain and lock until they disappear
        {
            elapsed += Time.deltaTime;
        
        float progress = Mathf.Clamp01(elapsed/duration); //calc animation progress from 0 to 1
        lockVisuals.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, progress); //reduce the visuals' scales to zero
        yield return null; //wait until the next frame before continuing
        }
        lockVisuals.SetActive(false); //hide the chains and lock
        //targetDoor.doorAnimator.SetBool("IsOpen", true); //open the door once the lock and chains disappear
    }
    

}
