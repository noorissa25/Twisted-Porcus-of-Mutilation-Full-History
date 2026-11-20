using UnityEngine;

namespace MagiciansForHire.Enemies
{
    // Sounds for the pig monster. Grunts while it wanders, a squeal when it spots the player,
    // snarls while chasing, and sounds for climbing out of the floor, attacking, getting hurt and dying.
    // It just watches what the pig is doing (MonsterAI.CurrentState) and plays the matching sound,
    // so none of the AI code had to change.
    // Setup: add this to the pig (same object as PigMonsterAI) and drag in the clips.
    // Any list can be left empty, that sound just won't play.
    [RequireComponent(typeof(MonsterAI))]
    [RequireComponent(typeof(AudioSource))]
    public class PigMonsterAudio : MonoBehaviour
    {
        [Header("One-off sounds (one is picked at random each time)")]
        [Tooltip("Climbing out of the floor (rumble, dirt, groan).")]
        [SerializeField] private AudioClip[] emergeSounds;
        [Tooltip("Spotted the player. A loud squeal or roar.")]
        [SerializeField] private AudioClip[] spottedSounds;
        [Tooltip("Bite / punch.")]
        [SerializeField] private AudioClip[] attackSounds;
        [Tooltip("Got shot or hit.")]
        [SerializeField] private AudioClip[] hurtSounds;
        [Tooltip("Dying squeal.")]
        [SerializeField] private AudioClip[] deathSounds;

        [Header("Repeating sounds")]
        [Tooltip("Calm grunts and snorts while it wanders around. Lets the player hear pigs before seeing them.")]
        [SerializeField] private AudioClip[] idleSounds;
        [Tooltip("Seconds between idle grunts (random between X and Y).")]
        [SerializeField] private Vector2 idleSoundInterval = new Vector2(4f, 9f);
        [Tooltip("Angry snarls while it chases the player.")]
        [SerializeField] private AudioClip[] chaseSounds;
        [Tooltip("Seconds between chase snarls (random between X and Y).")]
        [SerializeField] private Vector2 chaseSoundInterval = new Vector2(1.5f, 3f);

        [Header("Audio")]
        [SerializeField, Range(0f, 1f)] private float volume = 1f;
        [Tooltip("Random pitch change for each sound so a group of pigs doesn't sound identical.")]
        [SerializeField, Range(0f, 0.5f)] private float pitchVariation = 0.15f;
        [Tooltip("How far (meters) away the pig can still be heard.")]
        [SerializeField, Min(1f)] private float hearingDistance = 25f;

        private MonsterAI monster;
        private AudioSource audioSource;
        private MonsterAI.State lastState;
        private float nextRepeatSoundTime;

        // If EnemyHitFeedback is on this pig, it plays a hurt sound on every hit,
        // so we skip ours when the pig flinches (otherwise you'd hear two at once)
        private EnemyHitFeedback hitFeedback;

        private void Awake()
        {
            monster = GetComponent<MonsterAI>();
            hitFeedback = GetComponent<EnemyHitFeedback>();

            audioSource = GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
            // 3D sound so the player can tell where the pig is
            audioSource.spatialBlend = 1f;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.minDistance = 2f;
            audioSource.maxDistance = hearingDistance;
        }

        private void OnEnable()
        {
            lastState = monster.CurrentState;

            // Ambush pigs get turned on already emerging, so play that sound straight away
            if (lastState == MonsterAI.State.Emerging)
            {
                PlayRandom(emergeSounds);
            }

            // Don't have every pig in a room grunt on the same frame
            nextRepeatSoundTime = Time.time + Random.Range(idleSoundInterval.x, idleSoundInterval.y);
        }

        private void Update()
        {
            MonsterAI.State state = monster.CurrentState;

            if (state != lastState)
            {
                OnStateChanged(lastState, state);
                lastState = state;
            }

            PlayRepeatingSounds(state);
        }

        private void OnStateChanged(MonsterAI.State from, MonsterAI.State to)
        {
            switch (to)
            {
                case MonsterAI.State.Emerging:
                    PlayRandom(emergeSounds);
                    break;
                case MonsterAI.State.Alerted:
                    PlayRandom(spottedSounds);
                    break;
                case MonsterAI.State.Attack:
                    PlayRandom(attackSounds);
                    break;
                case MonsterAI.State.Hurt:
                    if (hitFeedback == null || !hitFeedback.PlaysHurtSounds)
                    {
                        PlayRandom(hurtSounds);
                    }
                    break;
                case MonsterAI.State.Dead:
                    // Cut off whatever it was saying so the death squeal is clear
                    audioSource.Stop();
                    PlayRandom(deathSounds);
                    break;
                case MonsterAI.State.Chase:
                    // Wait a moment before the first snarl, the spotted squeal is probably still playing
                    nextRepeatSoundTime = Time.time + Random.Range(chaseSoundInterval.x, chaseSoundInterval.y);
                    break;
            }
        }

        private void PlayRepeatingSounds(MonsterAI.State state)
        {
            if (Time.time < nextRepeatSoundTime)
            {
                return;
            }

            switch (state)
            {
                case MonsterAI.State.Idle:
                case MonsterAI.State.Patrol:
                case MonsterAI.State.Investigate:
                case MonsterAI.State.Search:
                    PlayRandom(idleSounds);
                    nextRepeatSoundTime = Time.time + Random.Range(idleSoundInterval.x, idleSoundInterval.y);
                    break;
                case MonsterAI.State.Chase:
                    PlayRandom(chaseSounds);
                    nextRepeatSoundTime = Time.time + Random.Range(chaseSoundInterval.x, chaseSoundInterval.y);
                    break;
            }
        }

        private void PlayRandom(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0)
            {
                return;
            }

            AudioClip clip = clips[Random.Range(0, clips.Length)];
            if (clip == null)
            {
                return;
            }

            audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            audioSource.PlayOneShot(clip, volume);
        }
    }
}
