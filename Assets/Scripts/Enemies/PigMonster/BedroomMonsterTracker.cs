using UnityEngine;

public class BedroomMonsterTracker : MonoBehaviour
{

public PaulDialogue paulDialogue; //paul's call
public int totalMonsters; //total nunmber of bedroom monsters
private int defeatedMonsters = 0; //number of monsters defeated
private bool callTriggered = false; //prevents repeated calls

    public void MonsterDefeated()
    {
        if (callTriggered) //prevent the call to trigger again
        {
            return;
        }
        defeatedMonsters++; //increase the defeat count
        if (defeatedMonsters >= totalMonsters) //check if all bedroom onsters have been killed
        {
            callTriggered = true;
            paulDialogue.BedroomCall(); //trigger Paul's seconf phone call
        }
        
    }
}
