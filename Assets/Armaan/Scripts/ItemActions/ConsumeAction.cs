using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class ConsumeAction : MonoBehaviour
{

    public float healthRestoreAmount = 0;
    public float healthRegenRateAdd = 0; 
    public float staminaRegenRateMultiplier = 1f;
    public int holdDuration;
    public Key consumeKeyCode;
    private KeyControl consumeKey;
    private EquipManager equipManager;

    public void Start()
    {
        consumeKey = Keyboard.current[consumeKeyCode];
        equipManager = GetComponent<EquipManager>();
    }

    public void Update()
    {
        if (equipManager != null && equipManager.equipped && consumeKey.isPressed)
        {
            StartCoroutine(ConsumeRoutine());
        } 
    }

    private System.Collections.IEnumerator ConsumeRoutine()
    {
        ConsumeBarUI.Instance.StartConsume(holdDuration);

        float elapsed = 0f;

        while (elapsed < holdDuration)
        {
            if (!consumeKey.isPressed)
            {
                ConsumeBarUI.Instance.CancelConsume(); 
                yield break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        equipManager.player.GetComponent<InventorySystem>().DeleteItem(equipManager.inventoryIndex);

        equipManager.player.GetComponent<PlayerHealth>().RegenHealth(healthRestoreAmount);
        equipManager.player.GetComponent<PlayerHealth>().AddRegenRate(healthRegenRateAdd);
        equipManager.player.GetComponent<StaminaManager>().AddMultiplier(staminaRegenRateMultiplier);
    }

    void OnDestroy()
    {
        if (ConsumeBarUI.Instance)
        {
            ConsumeBarUI.Instance.CancelConsume(); 
        }
    }
}
