using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public GameObject healthBarPrefab;
    public float yOffset = 1f;
    public int maxHealth = 100;
    public int currentHealth;

    private Slider healthBar;
    private Transform healthBarTransform;
    private Camera mainCamera;
    private float height;

    private float timeSinceLastHealthChange = 0f;
    private float healthBarVisibleDuration = 3f;
    private CanvasGroup healthBarCanvasGroup;

    void Start()
    {
        Canvas worldCanvas = GameObject.Find("WorldSpaceCanvas")?.GetComponent<Canvas>();
        GameObject hb = Instantiate(healthBarPrefab, worldCanvas.transform);
        healthBar = hb.GetComponent<Slider>();
        healthBarTransform = hb.transform;

        // Add CanvasGroup for fading/visibility control
        healthBarCanvasGroup = hb.AddComponent<CanvasGroup>();
        healthBarCanvasGroup.alpha = 0; // Start hidden

        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            height = collider.bounds.size.y;
        }

        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (healthBarTransform != null)
        {
            healthBarTransform.position = transform.position + Vector3.up * (height / 2 + yOffset);
            healthBarTransform.forward = mainCamera.transform.forward;

            if (healthBarCanvasGroup.alpha > 0)
            {
                timeSinceLastHealthChange += Time.deltaTime;
                if (timeSinceLastHealthChange >= healthBarVisibleDuration)
                {
                    healthBarCanvasGroup.alpha = 0; // Hide
                }
            }
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        healthBar.value = currentHealth;

        // Show health bar and reset timer
        if (healthBarCanvasGroup != null)
        {
            healthBarCanvasGroup.alpha = 1;
            timeSinceLastHealthChange = 0f;
        }

        if (currentHealth <= 0)
        {
            Destroy(healthBar.gameObject);
            DoorController.enemiesKilled++;
            Destroy(gameObject);
        }
    }
}
