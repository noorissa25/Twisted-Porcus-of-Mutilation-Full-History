using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class PaulDialogue : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel; //Paul's dialogue panel
    public TextMeshProUGUI dialogueText; //Paul's dialogue text
    public GameObject skipDialogueText; //skip Paul's yap
    
    [Header("Dialogue Settings")]
    public float typingSpeed = 0.03f; //delay between characters
    public float displayDuration = 8f; //reading time after typing
    public QuestManager questManager; //manages the player's curr obj
    public PlayerControl playerControl; //controls player movement during dialogue
    [Header("Incoming Call")]
    public bool callOnStart = true; //call the player when the game starts
    public AudioSource buzzAudio; //phone vibration sound
    [TextArea(3, 6)]
    public string[] openingDialogue = new string[3]; // Paul's first message
    [TextArea(3, 6)]
    public string[] bedroomDialogue = new string[3];
    [TextArea(3, 6)]
    public string[] longNeckDialogue = new string[3];
    [TextArea(3, 6)]
    public string[] cafeDialogue = new string[3];
    private bool waitingForAnswer = false; //waiting for an answer
    private Coroutine dialogueCoroutine; //current dialog coroutine
    private string[] currentDialogue;
    private bool isTyping = false;
    private bool advanceDialogue = false;
    private void Awake()
    {
        dialoguePanel.SetActive(false); //hide the dialogue panel 
    }

    private void Start()
    {
        if (callOnStart) //start Paul's call when game begins
        {
            OpeningCall();
        }
    }
    private void Update()
    {
        // //wait for the player to press E to answer the call
        // if (waitingForAnswer && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        // {
        //     AnswerCall();
        // }
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) {
            if (waitingForAnswer)
            {
                AnswerCall();
            }
            else if (dialogueCoroutine != null)
            {
                if (isTyping)
                {
                    isTyping = false;
                }
                else{
                    advanceDialogue = true;
                }
            }
        }
    }
    
    public void OpeningCall() //call at beginning of the game
    {
        IncomingCall(openingDialogue);
    }
    public void BedroomCall() //call after defeating bedroom monsters
    {
        IncomingCall(bedroomDialogue);
    }
    public void LongNeckCall() //call after defeating long neck monster
    {
        IncomingCall(longNeckDialogue);
    }
    public void CafeCall() //call after defeating the cafe monster
    {
        IncomingCall(cafeDialogue);
    }
    public void IncomingCall(string[] messages) //display the incoming call notification
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine); //stopp prev dialogue
            dialogueCoroutine = null;
            playerControl.SetMovementEnabled(true); //restore if call is interrupted
        }
        currentDialogue = messages;
        waitingForAnswer = true;
        dialoguePanel.SetActive(true);
        skipDialogueText.SetActive(false); //hide skip text during incoming call
        dialogueText.text = "*Buzz... *Buzz.. \nPress E to answer";
        if (buzzAudio != null) //play the phone buzzing sound
        {
            buzzAudio.Play();
        }
    }
    private void AnswerCall() //answer paul's call
    {
        waitingForAnswer = false;
        playerControl.SetMovementEnabled(false); //disable player movement
        if (buzzAudio != null) //stop the phone buzzing sound
        {
            buzzAudio.Stop();
        }
        skipDialogueText.SetActive(true); //show skip
        dialogueCoroutine = StartCoroutine(DisplayDialogue(currentDialogue)); //start the convo
        //ShowDialogue(openingDialogue); //display a new dialogue message
    }
    // public void ShowDialogue(string message) //display a new dialogue message
    // {
    //     if (dialogueCoroutine != null) //stop the prev dialogue if one is already playing
    //     {
    //         StopCoroutine(dialogueCoroutine);
    //     }
    //     dialogueCoroutine = StartCoroutine(DisplayDialogue(message));
    // }
    private IEnumerator DisplayDialogue(string[] messages) //display the message using a typewriter effect
    {
        dialoguePanel.SetActive(true);
        foreach(string message in messages)
        {
        dialogueText.text = ""; //clear the prev message
        isTyping = true;
        advanceDialogue = false;
        foreach(char letter in message)
        {
            if (!isTyping)
            {
                break;
            }
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        // yield return new WaitForSeconds(displayDuration);
        dialogueText.text = message;
        isTyping = false;
        float elapsedTime = 0f;
        while (elapsedTime < displayDuration && !advanceDialogue)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        }
        FinishDialogue(messages);
    }

    // private void SkipDialogue()
    // {
    //     StopCoroutine(dialogueCoroutine); //stop paul's curr dialogue
    //     FinishDialogue(currentDialogue);
    // }
    private void FinishDialogue(string[] messages)
    {
        dialoguePanel.SetActive(false); //hide
        skipDialogueText.SetActive(false);
        dialogueCoroutine = null;
        playerControl.SetMovementEnabled(true); //restore player movement
        if (messages == openingDialogue)
        {
            questManager.UpdateObjective(1, "Head to the Security Office.");
        }
        else if (messages == longNeckDialogue)
        {
            questManager.UpdateObjective(13, "Head to the Morgue in the Basement.");
        } 
        else if (messages == cafeDialogue)
        {
            questManager.UpdateObjective(21, "Head to the Auditorium.");
        }
    }
}
