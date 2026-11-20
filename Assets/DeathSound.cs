using GDS.Core;
using UnityEngine;

public class DeathSound : MonoBehaviour
{
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private float volume = 1f;

    private AudioSource audioSource;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // This function will be targeted by the Animation Event
    public void PlayDeathSound()
    {
        AudioClip clip = deathSound;

        // PlayOneShot allows overlapping sounds without interrupting a previous step
        audioSource.PlayOneShot(clip, volume);
    }
}
