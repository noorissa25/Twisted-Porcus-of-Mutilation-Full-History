using UnityEngine;

public class CafeMonsterAudio : MonoBehaviour
{
    public AudioSource audioSource; //monster audio source
    public AudioClip generalSound; //general sound
    public AudioClip deathSound; //death sound
    public float minInterval = 5f; //min time bw sounds
    public float maxInterval = 10f; //max time ""
    private float nextSoundTime; //tracks when to play the next sound
    private bool isDead = false; //tracks if the monster is dead

    private void Start()
    {
        ScheduleNextSound(); //first sound
    }

    private void Update()
    {
        if (isDead)
        return; //no sounds after death

        if (Time.time >= nextSoundTime && !audioSource.isPlaying) //general sounds
        {
            audioSource.pitch = Random.Range(0.85f, 1.15f); //random pitch
            audioSource.PlayOneShot(generalSound); 
            ScheduleNextSound();
        }
    }
    private void ScheduleNextSound()
    {
        nextSoundTime = Time.time + Random.Range(minInterval, maxInterval); //random time between sounds
    }
    public void PlayDeathSound()
    {
        if (isDead)
        return;
        isDead = true;

        audioSource.Stop(); //stop general sounds and play death sound
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(deathSound);
    }
}


