using UnityEngine;
using UnityEngine.UI;

public class StaminaManager : MonoBehaviour
{
    public Slider staminaBar;
    public float maxStamina = 100;
    public float currentStamina;
    public float staminaRegenRate = 5;
    public bool canRegen = true;
    public float staminaRegenRateMultiplier = 1f;

    void Start()
    {
        currentStamina = maxStamina;
        if (staminaBar != null)
        {
            staminaBar.maxValue = maxStamina;
            staminaBar.value = currentStamina;
        }
    }

    void Update()
    {
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);

        if (staminaBar != null)
        {
            staminaBar.value = currentStamina;
        }

        if (canRegen && currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate * staminaRegenRateMultiplier * Time.deltaTime;
        }
    }

    public void ConsumeStamina(float amount)
    {
        currentStamina -= amount;
    }

    public void AddMultiplier(float multiplier)
    {
        staminaRegenRateMultiplier *= multiplier;
    }
}
