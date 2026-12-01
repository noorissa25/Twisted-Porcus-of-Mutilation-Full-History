using UnityEngine;
using TMPro;
using MagiciansForHire.Items;

public class QuestManager : MonoBehaviour
{
    public GameObject questPanel; //panel containing the current obj heading and text
    public TextMeshProUGUI objectiveText; //text displaying curr task
    private int currentQuestStep = 0; //tracks player's curr progress
    
    private void Awake()
    {
        questPanel.SetActive(false); //hide the obj panel when the game starts.
        
    }
    private void OnEnable()
    {
        KeyPickup.KeyCollected += OnKeyCollected; //listen for key pickpus
    }
    private void OnDisable()
    {
        KeyPickup.KeyCollected -= OnKeyCollected; //stop listening for key pickups
    }
    private void OnKeyCollected(string keyName)
    {
        if (keyName == "MasterKey") //check if the player collected the final boss key
        {
            UpdateObjective(23, "Head to the hospital entrance and escape.");
        }
    }

    public void UpdateObjective(int questStep, string objective)
    {
        if (questStep <= currentQuestStep) //prevents prev cor completed obj from reappearing when they visit the room again
        {
            return;
        }
        currentQuestStep = questStep; //update the player's curr quest progress
        objectiveText.text = objective; //display the new obj message
        questPanel.SetActive(true); //make the obj panel visible
    }
}
