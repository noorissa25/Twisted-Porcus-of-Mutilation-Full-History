using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;

    public AudioClip music;

    private void Start()
    {
        musicSource.clip = music;
        musicSource.Play();
    }
}
