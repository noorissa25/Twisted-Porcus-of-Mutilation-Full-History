using UnityEngine;

public class QuestTrigger : MonoBehaviour
{
    public QuestManager questManager; //manages the player's curr obj
    public int questStep; //step number for this obj
    [TextArea(2, 4)]
    public string objective; //new obj displayed to the player

   private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) //check if the player entered the room
        {
            questManager.UpdateObjective(questStep, objective); //update curr obj
        }
        
    }
}
