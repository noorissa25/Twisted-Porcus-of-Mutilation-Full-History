using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject screen;
    [SerializeField] private GameObject mapScreen;
    [SerializeField] private GameObject floorMap1;
    [SerializeField] private GameObject floorMap2;
    [SerializeField] private GameObject optionsScreen;
    private bool pause = false;
    private bool active;
    private float one = 1f;
    private float zero = 0f;

    // YP: Used to close the inventory with Escape instead of opening the pause menu on top of it
    private PlayerControl player;

    // YP: Other scripts (like PlayerControl) check this so the player can't shoot while the game is paused
    public static bool IsPaused { get; private set; }

    Gamepad gamepad = Gamepad.current;

    void Start()
    {
        player = FindFirstObjectByType<PlayerControl>();
        pause = false;
        IsPaused = false;
        panel?.SetActive(false);
        optionsScreen.SetActive(false);
        HandleTime(one,CursorLockMode.Locked,false);
    }

    public void isPaused()
    {
        if (pause == true)
        {
            Resume();
        }
        else
        {
            if(screen != null && screen.activeSelf){
                active = true;
            }
            else{
                active = false;
            }
            pause = true;
            IsPaused = true;
            panel?.SetActive(true);
            ScreenVisible(false);
            HandleTime(zero,CursorLockMode.None,true);
            
        }
    }

    void Update()
    {
        if (pause)
        {
            Time.timeScale = zero;
           
        }

        bool escTrue = Input.GetKeyDown(KeyCode.Escape);
        bool pauseTrue =  (Input.GetKeyDown(KeyCode.P) || gamepad.leftShoulder.wasPressedThisFrame);
        if (escTrue && PuzzleChestInspection.IsAnyChestBeingInspected)
        {
            return;
        }

        // YP: If the inventory is open, Escape just closes it
        if (escTrue && player != null && player.IsInventoryOpen)
        {
            player.CloseInventory();
            return;
        }

        // YP: Don't open the pause menu on top of the inventory or the controls screen.
        // Pressing Resume would lock and hide the cursor while they are still open.
        if (!pause && player != null && player.IsInventoryOpen)
        {
            return;
        }
        if (!pause && MagiciansForHire.UI.ControlsScreen.IsOpen)
        {
            return;
        }
        // NI: Don't pause on top of the Game Over screen. Resume would unpause the game while the player is dead.
        if (!pause && MagiciansForHire.UI.GameOverScreen.IsShowing)
        {
            return;
        }
        if (escTrue && MagiciansForHire.UI.ControlsScreen.LastClosedFrame == Time.frameCount)
        {
            return;
        }
        
        if(escTrue || pauseTrue)
        {
            isPaused();
        }
    }

   public void Resume()
    {
        pause = false;
        IsPaused = false;
        panel?.SetActive(false);
        if (active)
        {
            ScreenVisible(true);
        }
        HandleTime(one, CursorLockMode.Locked, false);
    }

    private void ScreenVisible(bool visible)
    {
        if (screen != null)
        {
            if(transform != screen.transform){
                if(transform.IsChildOf(screen.transform) == false){
                     screen.SetActive(visible);
                }
            }
        }
    }

    public void Menu()
    {
        IsPaused = false;
        HandleTime(one,CursorLockMode.None,true);
        SceneManager.LoadScene("StartMenu");
    }

    public void Quit()
    {
        IsPaused = false;
        HandleTime(one,CursorLockMode.None,true);
        Application.Quit();
    }

    public void Map()
    {
        mapScreen.SetActive(true);
        floorMap1.SetActive(true);
        floorMap2.SetActive(false);
        panel?.SetActive(false);
    }

    public void Floor1()
    {
        floorMap1.SetActive(true);
        floorMap2.SetActive(false);
    }

    public void Floor2()
    {
        floorMap1.SetActive(false);
        floorMap2.SetActive(true);
    }

    public void Options()
    {
        optionsScreen.SetActive(true);
        panel?.SetActive(false);
    }

    public void Back()
    {
        optionsScreen.SetActive(false);
        mapScreen.SetActive(false);
        panel?.SetActive(true);
    }

    private void HandleTime(float timeScale, CursorLockMode lockState, bool cursorVisible){
        Time.timeScale = timeScale;
        Cursor.lockState = lockState;
        Cursor.visible = cursorVisible;
    }

}
