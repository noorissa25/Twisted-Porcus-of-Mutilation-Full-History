using UnityEngine;

public class QuestObjectiveEvent : MonoBehaviour
{
    public QuestManager questManager; //manages the player's cur obj
    public int questStep; //step number for this obj
    [TextArea(2, 4)]
    public string objective; //new obj displayed to the player
    public void AdvanceObjective()
    {
        questManager.UpdateObjective(questStep, objective); //update curr obj
    }
}
