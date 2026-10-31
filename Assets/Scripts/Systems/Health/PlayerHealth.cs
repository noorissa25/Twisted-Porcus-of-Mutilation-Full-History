using UnityEngine;
using System.Collections;
using Microlight.MicroBar;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using MagiciansForHire.Combat;

// IDamageable lets monsters hurt the player (melee swipes, thrown goop, etc.)
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] MicroBar healthBar;
    
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("Game Over Screen")]
    public GameObject gameOverScreen;

    [Header("Player Input Accessibility")] PlayerInput playerInput;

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

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        Debug.Log("Player died.");

        if (playerInput != null)
        {
            playerInput.actions.Disable();
        }

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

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

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeDamage(10f);
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            HealOverTime(10f, 10f);
        }
    }
}
