using GDS.Core;
using UnityEngine;

public class CharacterFootsteps : MonoBehaviour
{
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float volume = 0.5f;

    private AudioSource audioSource;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // This function will be targeted by the Animation Event
    public void PlayFootstepSound()
    {
        if (footstepClips.Length == 0)
        {
            return;
        }

        // Pick a random clip from our array for auditory variety
        int randomIndex = Random.Range(0, footstepClips.Length);
        AudioClip clip = footstepClips[randomIndex];

        // PlayOneShot allows overlapping sounds without interrupting a previous step
        audioSource.PlayOneShot(clip, volume);
    }
}
