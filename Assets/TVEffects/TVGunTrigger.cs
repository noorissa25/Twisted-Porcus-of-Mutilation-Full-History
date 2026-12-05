using UnityEngine;

public class TVGunTrigger : MonoBehaviour
{
    public GameObject tvScreen; //animated static screen
    public AudioSource staticAudio; //tv static sound
    public string gunName; //name of the gun that triggers the tv
    private bool hasTriggered = false; //prevents repeated activation
    
    private void OnEnable()
    {
        ItemInteract.ItemPickedUp += OnGunPickedUp; //turn on when gun picked up
    }

    private void OnDisable()
    {
        ItemInteract.ItemPickedUp -= OnGunPickedUp;
    }

    private void OnGunPickedUp(string itemName)
    {
        if (itemName == gunName && !hasTriggered)
        {
            hasTriggered = true;
            tvScreen.SetActive(true); //turn on the tv
            if (staticAudio != null)
            {
                staticAudio.Play(); //play the static sound
            }
        }
    }
}
