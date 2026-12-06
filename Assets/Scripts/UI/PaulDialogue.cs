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
    public AudioSource voiceAudio; //Paul's voice
    public AudioClip[] openingVoice = new AudioClip[3];
    public AudioClip[] bedroomVoice = new AudioClip[3];
    public AudioClip[] longNeckVoice = new AudioClip[3];
    public AudioClip[] cafeVoice = new AudioClip[3];
    private AudioClip[] currentVoice; //current clip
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

    Gamepad gamepad = Gamepad.current;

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
        if ((Keyboard.current != null || gamepad != null)  && (Keyboard.current.eKey.wasPressedThisFrame || gamepad.buttonSouth.wasPressedThisFrame)) {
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
        currentVoice = openingVoice;
        IncomingCall(openingDialogue);
    }
    public void BedroomCall() //call after defeating bedroom monsters
    {
        currentVoice = bedroomVoice;
        IncomingCall(bedroomDialogue);
    }
    public void LongNeckCall() //call after defeating long neck monster
    {
        currentVoice = longNeckVoice;
        IncomingCall(longNeckDialogue);
    }
    public void CafeCall() //call after defeating the cafe monster
    {
        currentVoice = cafeVoice;
        IncomingCall(cafeDialogue);
    }
    public void IncomingCall(string[] messages) //display the incoming call notification
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine); //stopp prev dialogue
            if (voiceAudio != null)
            {
                voiceAudio.Stop(); //stop the prev voiceover
            }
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
        for (int i = 0; i < messages.Length; i++)
        {
            string message = messages[i];
            dialogueText.text = ""; //clear the prev message
            isTyping = true;
            advanceDialogue = false;
            AudioClip clip = null;
            if (currentVoice != null && i < currentVoice.Length) //find the voiceover for the curr message
            {
                clip = currentVoice[i];
            }
            bool hasVoice = clip != null && voiceAudio != null;
            if (hasVoice)
            {
                voiceAudio.clip = clip;
                voiceAudio.Play(); //play Paul's voice
                while (voiceAudio.isPlaying && isTyping) //sync the typing with voiceover
                {
                    float progress = voiceAudio.time / clip.length;
                    int letters = Mathf.Clamp(Mathf.FloorToInt(progress * message.Length), 0, message.Length);
                    dialogueText.text = message.Substring(0, letters);
                    yield return null;
                }
            } else{
            foreach(char letter in message)
            {
                if (!isTyping)
                {
                    break;
                }
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
            }
        }
        // yield return new WaitForSeconds(displayDuration);
        dialogueText.text = message;
        isTyping = false;
        if (hasVoice)
        {
            while (voiceAudio.isPlaying && !advanceDialogue) //wait for Paul to finish speaking
            {
                yield return null;
            }
            voiceAudio.Stop(); //stop audio if skipped
        } else {
            float elapsedTime = 0f;
            while (elapsedTime < displayDuration && !advanceDialogue)
            {
                elapsedTime += Time.deltaTime;
                yield return null;
            }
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
