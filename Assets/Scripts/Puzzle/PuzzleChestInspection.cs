using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PuzzleChestInspection : MonoBehaviour
{
    [Header("Chest Opening Notification")]
    public NotificationUI notificationUI; //making notification for box is opening
    [Header("Inspection Instructions")]
    public GameObject inspectionInstructions;
    public GameObject chestPrefab; //chest prefab during inspection
    public Transform inspectionPoint; //the position in front of player's camera
    public Camera playerCamera; //reference tp player's camera
    public float interactionDistance = 3f; //max dist for interacting with chest
    private bool isInspecting = false; //tracks whether the player is inspecting the chest
    public static bool IsAnyChestBeingInspected {get; private set;}
    private bool isPuzzleZoomed = false; //tracks is player viewing the tile game
    private bool isPuzzleSolved = false; //tracks if puzzle is completed
    private GameObject inspectionChest; //stores the temp chest during inspection
    private bool playerInRange = false; //changing it to trigger based interaction
    public Camera inspectionCamera; //camera used for the close up inspection (resident evil)
    public Transform chestDisplayPoint; //position where the chest appears during inspection
    public GameObject inspectionCanvas; //the blurred background
    public GameObject slidingPuzzlePanel; //2D sliding tile puzzle
    public GameObject cafeKeyInteractionPrompt;
    public GameObject puzzleBoxInteractionPrompt;
    public GameObject cafeKey; //key revealed after solving the puzzle
    public SlidingTilePuzzle SlidingTilePuzzle; //reference to script
    private int orignalLayer; //orig chest layer
    public Camera roomCaptureCamera; //capture a screenshot of the room
    public RenderTexture roomCaptureTexture; //stores frozen image of the room
    public GameObject playerModel; //playermodel
    public PlayerControl playerControl; //ref the crosshair
    
  

    void Start()
    {
        SlidingTilePuzzle.OnPuzzleSolved += PuzzleCompleted; //listen for when the player completes it
    }
    void Update()
    {
        if (Keyboard.current == null)
        
        return; //check if player presses E
        

        if (isInspecting && Keyboard.current.escapeKey.wasPressedThisFrame)
        { //press ESC to exit inspection
            StopInspection();
            // isPuzzleZoomed = false;
            return; //if alread inspecting, exit inspection mode
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {//check if the player presses E
            if (isInspecting)
            {
                if (!isPuzzleZoomed && !isPuzzleSolved)
                {
                    isPuzzleZoomed = true;
                    inspectionChest.SetActive(false); //hide the chest
                    slidingPuzzlePanel.SetActive(true); //show the 2D puzzle
                    inspectionInstructions.SetActive(false); //hide instructions during puzzle
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    Debug.Log("Puzzle zoom requested");
                }
                return;
            }
            
        // Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward); //ray from the center of the player's camera.
        // if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance) && (hit.transform == transform || hit.transform.IsChildOf(transform))) //if ray hits the chest
        // {
        //     StartInspection();
        // } //was really awkward
            if (playerInRange && !isPuzzleSolved)
            {
                StartInspection();
            }
        }
        
    }

    void PuzzleCompleted()
    {
        isPuzzleZoomed = false; //exit puzzle mode
        isPuzzleSolved = true; //puzzle completed
        cafeKey.SetActive(true);
        slidingPuzzlePanel.SetActive(false); //hide the sliding puzzle
        inspectionChest.SetActive(true); //show the 3D box again
        Animator boxAnimator = inspectionChest.GetComponent<Animator>(); //get the animator attached to the inspected box
        if (boxAnimator != null)
        {
            boxAnimator.SetTrigger("OpenBox"); //play the opening animation
        }
        Animator originalBoxAnimator = GetComponentInChildren<Animator>(); //open the box on the desk
        if (originalBoxAnimator != null)
        {
            Debug.Log("Original box Animator found " + originalBoxAnimator.gameObject.name);
            originalBoxAnimator.SetTrigger("OpenBox"); //keep the real box open
        }
        else{
            Debug.LogWarning("Orignal box Animator NOT found!");
        }
        Cursor.lockState = CursorLockMode.Locked; //lock the cursor
        Cursor.visible = false; //hide cursor
        Debug.Log("The chest is opening!");
        notificationUI.ShowNotification("The box is opening!");
        StartCoroutine(ExitAfterOpening());
    }
    IEnumerator ExitAfterOpening()
    {
        yield return new WaitForSeconds(2f);
        StopInspection();
    }
    void StartInspection()
    {   
        StartCoroutine(CaptureRoom());

    }
        //capture the room before switching to inspection mode
        // roomCaptureCamera.transform.SetPositionAndRotation(playerCamera.transform.position, playerCamera.transform.rotation);
        // roomCaptureCamera.targetTexture = roomCaptureTexture;
        // roomCaptureCamera.gameObject.SetActive(true);
        // roomCaptureCamera.Render();
        // roomCaptureCamera.gameObject.SetActive(false);
        //create a temp copy of chest
        
    IEnumerator CaptureRoom()
    {
        isInspecting = true;
        if (playerControl != null && playerControl.reticle != null)
        {
            playerControl.reticle.SetActive(false); //hide crosshair during inspection
        }
        IsAnyChestBeingInspected = true;
        puzzleBoxInteractionPrompt.SetActive(false);
        cafeKeyInteractionPrompt.SetActive(false);
        // playerModel.SetActive(false); //hide the player from being in the picture
        foreach (Renderer renderer in playerModel.GetComponentsInChildren<Renderer>())
        {
            renderer.enabled = false;
        }
        roomCaptureCamera.transform.SetPositionAndRotation(playerCamera.transform.position, playerCamera.transform.rotation);
        roomCaptureCamera.targetTexture = roomCaptureTexture;
        roomCaptureCamera.gameObject.SetActive(true);
        yield return new WaitForEndOfFrame();
        roomCaptureCamera.gameObject.SetActive(false);
        inspectionChest = Instantiate(chestPrefab, chestDisplayPoint.position, chestDisplayPoint.rotation, chestDisplayPoint);
        if (isPuzzleSolved)
        {
            Animator animator = inspectionChest.GetComponent<Animator>();
            if (animator != null)
            {
                animator.Play("CafePuzzleBox_Open", 0, 1f);
                animator.Update(0f);
            }
        }
        inspectionChest.AddComponent<PuzzleChestRotation>(); //allow the copy to rotate
        int inspectionLayer = LayerMask.NameToLayer("PuzzleInspection"); //copy only visibile to inspection camera
        foreach(Transform child in inspectionChest.GetComponentsInChildren<Transform>(true))
        {
            child.gameObject.layer = inspectionLayer;
        }
        foreach(Collider col in inspectionChest.GetComponentsInChildren<Collider>())
        {
            col.enabled = false; //disable the inspection copy's collider
        }
        foreach(Rigidbody rb in inspectionChest.GetComponentsInChildren<Rigidbody>())
        { //disbale physics on the inspection copy
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }
        foreach(PuzzleChestInspection script in inspectionChest.GetComponentsInChildren<PuzzleChestInspection>())
        {
            script.enabled = false; //prevent the copy from using this script
        }
        foreach(Renderer renderer in GetComponentsInChildren<Renderer>())
        {
            renderer.enabled = false; //hide the orig chest while inspecting
        }
        // playerModel.SetActive(false);
        playerCamera.gameObject.SetActive(false);
        inspectionCamera.gameObject.SetActive(true); //enable the inspection camera
        inspectionCanvas.SetActive(true); //blurred background
        inspectionInstructions.SetActive(true);
    }
    void StopInspection()
    {
        Destroy(inspectionChest); //remove the temp chest
        roomCaptureCamera.gameObject.SetActive(false);
        foreach(Renderer renderer in GetComponentsInChildren<Renderer>())
        {
            renderer.enabled = true; //show the orig chest
        }
        // playerModel.SetActive(true);
        foreach (Renderer renderer in playerModel.GetComponentsInChildren<Renderer>())
        {
            renderer.enabled = true;
        }
        playerCamera.gameObject.SetActive(true);
        inspectionCamera.gameObject.SetActive(false); //hide
        inspectionCanvas.SetActive(false); //restore
        inspectionInstructions.SetActive(false);
        slidingPuzzlePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isInspecting = false;
        if (playerControl != null && playerControl.reticle != null)
        {
            playerControl.reticle.SetActive(playerControl.HasEquippedWeapon);
        }
        IsAnyChestBeingInspected = false;
        isPuzzleZoomed = false;
        puzzleBoxInteractionPrompt.SetActive(playerInRange && !isPuzzleSolved);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true; //check if the player entered the trigger
            if (!isPuzzleSolved && !isInspecting)
            {
                puzzleBoxInteractionPrompt.SetActive(true);
            }
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) //if player left trigger area
        {
            playerInRange = false;
            puzzleBoxInteractionPrompt.SetActive(false);
        }
    }
    void OnDestroy()
    {
        if (SlidingTilePuzzle != null) //stop listening when this object is destroyed
        {
            SlidingTilePuzzle.OnPuzzleSolved -= PuzzleCompleted;
        }
    }
}
