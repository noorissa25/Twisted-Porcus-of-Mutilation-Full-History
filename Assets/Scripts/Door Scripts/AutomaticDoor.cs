using UnityEngine;

public class AutomaticDoor : MonoBehaviour
{
    public Animator doorAnimator;
    public bool isLocked = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isLocked)
        {
            doorAnimator.SetBool("IsOpen", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            doorAnimator.SetBool("IsOpen", false);
        }
    }
}
