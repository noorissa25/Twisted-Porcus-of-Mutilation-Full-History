using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class PaulDialogue : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel; //Paul's dialogue panel
    public TextMeshProUGUI dialogueText; //Paul's dialogue text

    [Header("Dialogue Settings")]
    public float typingSpeed = 0.03f; //delay between characters
    public float displayDuration = 5f; //reading time after typing

    [Header("Incoming Call")]
    public bool callOnStart = true; //call the player when the game starts

    [TextArea(3, 6)]
    public string openingDialogue; // Paul's first message
    public AudioSource buzzAudio; //phone virbation sound
    private bool waitingForAnswer = false; //waiting for an answer
    private Coroutine dialogueCoroutine; //current dialog coroutine

    private void Awake()
    {
        dialoguePanel.SetActive(false); //hide the dialogue panel 
    }

    private void Start()
    {
        if (callOnStart) //start Paul's call when game begins
        {
            IncomingCall();
        }
    }
    private void Update()
    {
        //wait for the player to press E to answer the call
        if (waitingForAnswer && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            AnswerCall();
        }
    }
    public void IncomingCall() //display the incoming call notification
    {
        waitingForAnswer = true;
        dialoguePanel.SetActive(true);
        dialogueText.text = "*Buzz... *Buzz.. \nPress E to answer";
        if (buzzAudio != null) //play the phone buzzing sound
        {
            buzzAudio.Play();
        }
    }
    private void AnswerCall() //answer paul's call
    {
        waitingForAnswer = false;
        if (buzzAudio != null) //stop the phone buzzing sound
        {
            buzzAudio.Stop();
        }
        ShowDialogue(openingDialogue); //display a new dialogue message
    }
    public void ShowDialogue(string message) //display a new dialogue message
    {
        if (dialogueCoroutine != null) //stop the prev dialogue if one is already playing
        {
            StopCoroutine(dialogueCoroutine);
        }
        dialogueCoroutine = StartCoroutine(DisplayDialogue(message));
    }
    private IEnumerator DisplayDialogue(string message) //display the message using a typewriter effect
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = ""; //clear the prev message
        foreach(char letter in message)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        yield return new WaitForSeconds(displayDuration);
        dialoguePanel.SetActive(false); //hide
        dialogueCoroutine = null;
    }
}
