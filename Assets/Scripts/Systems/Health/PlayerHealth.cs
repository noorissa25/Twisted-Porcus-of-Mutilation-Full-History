using UnityEngine;
using System.Collections;
using Microlight.MicroBar;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using MagiciansForHire.Combat;
using GLTFast.Schema;

// IDamageable lets monsters hurt the player (melee swipes, thrown goop, etc.)
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] MicroBar healthBar;
    
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("Game Over Screen")]
    public GameObject gameOverScreen;

    [Header("Death Settings")]
    [SerializeField] private float deathAnimationDuration = 6f;

    [Header("Death Sound")]
    [SerializeField] private AudioClip deathSound;
    AudioSource gameOverAudioSource;


    public Animator animator;
    public bool IsArmed { get; private set; }

    [Header("Player Input Accessibility")] PlayerInput playerInput;

    private PlayerControl playerControl;

    public float MaxHealth => maxHealth; 
    public float CurrentHealth => currentHealth;

    // YP: For IDamageable. The player is alive until their health reaches zero
    public bool IsAlive
    {
        get
        {
            return !isDead && currentHealth > 0f;
        }
    }

    private Coroutine regenerationCoroutine;

    private bool isDead; 


    private void Start()
    {
        healthBar.Initialize(CurrentHealth);
        healthBar.UpdateBar(currentHealth, true);
    }

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (gameOverAudioSource == null)
        {
            gameOverAudioSource = GetComponent<AudioSource>();
        }

        if (playerInput == null)
        {
            playerInput = GetComponent<PlayerInput>();
        }

        if(playerControl == null)
        {
            playerControl = GetComponent<PlayerControl>();
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        healthBar.UpdateBar(currentHealth, UpdateAnim.Damage);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    // YP: Overloaded function for IDamageable. This called by monster attacks and projectiles when they hit the player.
    public void TakeDamage(DamageInfo damage)
    {
        TakeDamage(damage.Amount);
    }

    public void HealOverTime(float amount, float duration)
    {
        if (amount <= 0f || duration <= 0f) 
        {
            return;
        }
        
        if(regenerationCoroutine != null)
        {
            StopCoroutine(regenerationCoroutine);
        }

        regenerationCoroutine = StartCoroutine(RegenerationHealth(amount, duration));
    }

    private IEnumerator RegenerationHealth(float amount, float duration)
    {
        float startingHealth = currentHealth;
        float targetHealth = Mathf.Min(startingHealth + amount, maxHealth);

        if (targetHealth <= startingHealth)
        {
            regenerationCoroutine = null;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration && currentHealth < targetHealth)
        {
            // Time.timeScale = 0 when paused,
            // so this timer stops while the game is paused.
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            currentHealth = Mathf.Lerp(
                startingHealth,
                targetHealth,
                progress
            );

            healthBar.UpdateBar(currentHealth, true);

            yield return null;
        }

        currentHealth = targetHealth;
        healthBar.UpdateBar(currentHealth, true);

        regenerationCoroutine = null;
    }

    public void DeathGrunt()
    {
        gameOverAudioSource.PlayOneShot(deathSound);
    }

    public void PlayDeathAnimation()
    {
        if (animator != null)
        {
            animator.SetBool("IsDead", true);
        }
    }


    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        Debug.Log("Player died.");

        // Stop health regeneration
        if (regenerationCoroutine != null)
        {
            StopCoroutine(regenerationCoroutine);
            regenerationCoroutine = null;
        }

        // Disable the Unity Input System actions
        if (playerInput != null)
        {
            playerInput.actions.Disable();
        }

        // Trigger the death animation
        PlayDeathAnimation();

        // Disable PlayerControl to prevent movement and shooting
        if (playerControl != null)
        {
            playerControl.enabled = false;
        }

        // Unlock cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Wait for the death animation to finish
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        yield return new WaitForSeconds(deathAnimationDuration);

        // Display Game Over screen
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }

        // Pause the game
        Time.timeScale = 0f;
    }


    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
