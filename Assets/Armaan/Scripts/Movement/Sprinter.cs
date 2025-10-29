using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class Sprinter : MonoBehaviour
{
    public Mover mover;
    public Key runKeyCode = Key.LeftShift;
    KeyControl runKey;
    public float sprintMultiplier = 2f;
    public bool isSprinting = false;
    float oldSpeed;

    public float staminaDrainRate = 10f;
    private StaminaManager staminaManager;

    bool canSprint = true;
    bool shiftWasReleased = true;

    void Start()
    {
        runKey = Keyboard.current[runKeyCode];
        oldSpeed = mover.speed;
        staminaManager = GetComponent<StaminaManager>();
    }

    void Update()
    {
        bool runPressed = runKey?.isPressed == true;

        if (!runPressed) shiftWasReleased = true;

        if (canSprint && runPressed &&
            staminaManager.currentStamina > 0 &&
            mover.isMoving && shiftWasReleased)
        {
            staminaManager.canRegen = false;
            isSprinting = true;
            mover.speed = oldSpeed * sprintMultiplier;
            staminaManager.ConsumeStamina(staminaDrainRate * Time.deltaTime);
            if (staminaManager.currentStamina <= 0)
            {
                canSprint = false;
                shiftWasReleased = false;
            }
        }
        else
        {
            isSprinting = false;
            mover.speed = oldSpeed;
            staminaManager.canRegen = true;
            if (!canSprint && staminaManager.currentStamina > 0)
                canSprint = true;
        }

        // —— adjust walkAudio pitch for sprint —— 
        if (mover.walkAudio)
            mover.walkAudio.pitch = isSprinting ? 1.3f : 1f;
    }
}
