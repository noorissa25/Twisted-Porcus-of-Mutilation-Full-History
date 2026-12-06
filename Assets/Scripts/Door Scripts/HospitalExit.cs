using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using MagiciansForHire.Items;
using TMPro;
using UnityEngine.SceneManagement;

public class HospitalExit : MonoBehaviour
{
    public GameObject doorInteractionCanvas; //shared door interaction canvas
    public TextMeshProUGUI roomNameText; //displays the entrance name
    public GameObject interactionPrompt; //K interact canvas
    public NotificationUI notificationUI; //displays notifications to the player
    public UnityEvent onExitUnlocked; //connect ending cutscene later
    private bool playerNearby = false; //tracks if player is neat the entrance
    private bool isUnlocked = false; //tracks if entrance has been unlocked
    [SerializeField] private AudioSource lockedDoorAudio; //try to open locked door sound
    private void Start()
    {
        interactionPrompt.SetActive(false); //hide K prompt
    }

    private void Update()
    {
        if (playerNearby && !isUnlocked && Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame) 
        {
            //check if player presses K while near the locked entrance
            if (KeyPickup.HasKey("MasterKey")) //check if player has the master key
            {
                UnlockExit(); //unlock the hospital entrance
                SceneManager.LoadScene(4);

            }
            else{
                if (lockedDoorAudio != null)
                {
                    lockedDoorAudio.Stop(); //restart sound if player presses K again
                    lockedDoorAudio.Play(); //play locked door tugging sound
                }
                notificationUI.ShowNotification("You need Dr. Halloway's Final Master Key to escape.");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) //check if player appraoched entrance
        {
            playerNearby = true;
            roomNameText.text = "Hospital Entrance"; //display entrance name
            doorInteractionCanvas.SetActive(true); //show room name cnavas
            if (!isUnlocked)
            {
                interactionPrompt.SetActive(true); //show K prompt if still locked
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) //check if player leaves the entrance
        {
            playerNearby = false;
            doorInteractionCanvas.SetActive(false); //hide the entrance name
            interactionPrompt.SetActive(false); //hide K prompt
        }
    }

    private void UnlockExit()
    {
        isUnlocked = true; //prevent player from unlocking the entrance again
        interactionPrompt.SetActive(false); //hide K prompt
        doorInteractionCanvas.SetActive(false); //hide entrance name
        notificationUI.ShowNotification("Hospital Entrance unlocked!");
        onExitUnlocked.Invoke(); //trigger ending cutscene event once the final master key is used
    }
}
