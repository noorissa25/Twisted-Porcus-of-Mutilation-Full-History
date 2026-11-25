using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject screen;
    private bool pause = false;
    private bool active;
    private float one = 1f;
    private float zero = 0f;

    // YP: Used to close the inventory with Escape instead of opening the pause menu on top of it
    private PlayerControl player;
  
    void Start()
    {
        player = FindFirstObjectByType<PlayerControl>();
        pause = false;
        panel?.SetActive(false);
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
        bool pauseTrue =  Input.GetKeyDown(KeyCode.P);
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
        
        if(escTrue || pauseTrue)
        {
            isPaused();
        }
    }

   public void Resume()
    {
        pause = false;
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
        HandleTime(one,CursorLockMode.None,true);
        SceneManager.LoadScene("StartMenu");
    }

    public void Quit()
    {
        HandleTime(one,CursorLockMode.None,true);
        Application.Quit();
    }

    private void HandleTime(float timeScale, CursorLockMode lockState, bool cursorVisible){
        Time.timeScale = timeScale;
        Cursor.lockState = lockState;
        Cursor.visible = cursorVisible;
    }

}
