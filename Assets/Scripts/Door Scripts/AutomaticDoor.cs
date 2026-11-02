using UnityEngine;

public class AutomaticDoor : MonoBehaviour
{
    public Animator doorAnimator;
    public bool isLocked = false;
    [Header("Door Sound Effects")]
    [SerializeField] private AudioSource doorCreakAudio; //sound played when the door opens

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isLocked)
        {
            doorAnimator.SetBool("IsOpen", true); //open door anim
            if (doorCreakAudio != null) //play creaking sound when door opens
            {
                doorCreakAudio.Play();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && doorAnimator.GetBool("IsOpen"))
        {
            doorAnimator.SetBool("IsOpen", false); //close door anim
            if (doorCreakAudio != null) //play creaking sound when door closes
            {
                doorCreakAudio.Play();
            }
        }
    }
}
