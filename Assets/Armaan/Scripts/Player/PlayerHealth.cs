using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100;
    public float currentHealth;
    public float healthRegenRate = 0;
    public Slider healthBar;

    // Assign your AudioSource here (with damage clip, Play On Awake = false)
    public AudioSource damageAudio;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }

    void Update()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBar != null)
            healthBar.value = currentHealth;

        if (currentHealth < maxHealth)
            currentHealth += healthRegenRate * Time.deltaTime;
    }

    public void TakeDamage(float damage)
    {
        // play damage sound
        if (damageAudio != null && damage > 0)
            damageAudio.Play();

        // apply damage
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBar != null)
            healthBar.value = currentHealth;

        if (currentHealth <= 0)
            SceneManager.LoadScene("DeathMenu");
    }

    public void AddRegenRate(float rate)
    {
        healthRegenRate += rate;
    }

    public void RegenHealth(float amount)
    {
        TakeDamage(-amount);
    }
}
