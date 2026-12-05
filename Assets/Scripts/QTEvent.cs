using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class QTEvent : MonoBehaviour
{
    public GameObject introduction;
    public GameObject QTEPanel;
    public TMP_Text instruction;
    public PlayerControl player;

    public int stepNumber = 0;

    private bool beginTutorial = false;
    private Vector3 beginPos;
    private float verifyMouse = 0f;
    private float timeCap = 0f;
    public GameObject finished;
    public GameObject healthBar;

    private string[] allInstructions =
    {
        "Use [W] [A] [S] [D] to move around.",
        "Move your mouse to look around.",
        "Find the Weapon and Press [E] to pick it up.",
        "Press [I] to open your inventory.",
        "Drag the weapon into the equipment slot.",
        "Press [I] to close your inventory.",
        "Left-click to shoot the enemy.",
        "Press [R] to reload your weapon."
    };

    [SerializeField] private GameObject crosshairs;

    void Start()
    {
        introduction.SetActive(true);
        QTEPanel.SetActive(false);
        finished.SetActive(false);
        crosshairs.SetActive(false);

        stepNumber = 0;
        bool available = false;
        PlayerAndCursorAttributes(available);
    }

    public void BeginTutorial()
    {
        introduction.SetActive(false);
        QTEPanel.SetActive(true);

        bool available = true;
        PlayerAndCursorAttributes(available);

        beginPos = player.transform.position;
        beginTutorial = true;

        instruction.text = allInstructions[stepNumber];
    }

    void Update()
    {
        if (!beginTutorial)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        //movement instruction
        if(stepNumber == 0)
        {
            Vector3 currPos = player.transform.position;
            Vector3 movement = currPos - beginPos;
            movement.y = 0f;
            if (4f <= movement.magnitude)
            {
                AdvanceStep();
            }
        }
        //moving around
        else if(stepNumber == 1)
        {
            timeCap += Time.deltaTime;
            Mouse currMouse = Mouse.current;
            if(currMouse != null)
            {
                verifyMouse += currMouse.delta.ReadValue().magnitude;
            }
            if(300 <= verifyMouse)
            {
                if(2f <= timeCap)
                {
                    AdvanceStep();
                }
            }   
        }
        //pick up weapon
          else if (stepNumber == 2)
        {
            if (keyboard.eKey.wasPressedThisFrame)
                AdvanceStep();
        }
        //inventory check
        else if (stepNumber == 3)
        {
            if (player.IsInventoryOpen)
                AdvanceStep();
        }
        //equip weapon
        else if (stepNumber == 4)
        {
            if (player.HasEquippedWeapon){
                crosshairs.SetActive(true);
                AdvanceStep();
            }
        }
        //close inventory
        else if (stepNumber == 5)
        {
            if (!player.IsInventoryOpen)
                AdvanceStep();
        }
        //left click to shoot
        else if(stepNumber == 6)
        {
            Mouse currMouse = Mouse.current;
            if(currMouse != null)
            {
                if (currMouse.leftButton.wasPressedThisFrame)
                {
                    AdvanceStep();
                }
            }  
        }
        //reloaded weapon
         else if (stepNumber == 7)
        {
            if (keyboard.rKey.wasPressedThisFrame)
            {
                beginTutorial = false;
                StartCoroutine(FinishTutorial());
            }
        }
    }

   private void AdvanceStep()
    {
    stepNumber+=1;

    int instructionsLength = allInstructions.Length;

    if (instructionsLength <= stepNumber)
    {
        CompleteTutorial();
        return;
    }
    instruction.text = allInstructions[stepNumber];
    }

    private void CompleteTutorial()
    {
        beginTutorial = false;

        QTEPanel.SetActive(false);
        finished.SetActive(true);

        PlayerAndCursorAttributes(false);
    }

public void EnterHospital()
    {
        PlayerAndCursorAttributes(true);
        SceneManager.LoadScene("LockerRoom");
    }


private IEnumerator FinishTutorial()
{
    instruction.text = "Reloading...";

    yield return new WaitForSeconds(4f);

    CompleteTutorial();
}


private void LateUpdate()
{
    if (healthBar != null)
    {
        if(healthBar.activeSelf == true)
            {
                 healthBar.SetActive(false);
            }
    }
}

private void PlayerAndCursorAttributes(bool available)
    {
        if(available == true)
        {
            player.enabled = true;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            player.enabled = false;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
    }
}