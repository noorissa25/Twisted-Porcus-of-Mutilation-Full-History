using UnityEngine;

public class HangingBodyDrop : MonoBehaviour
{
    public HingeJoint bodyJoint; //keeps the body hanging
    public AudioSource dropAudio; //body drop sound
    private bool hasDropped = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasDropped)
        {
            hasDropped = true;
            Destroy(bodyJoint); //the body will drop once triggered
            if (dropAudio != null)
            {
                dropAudio.Play();
            }
        }
    }
}
