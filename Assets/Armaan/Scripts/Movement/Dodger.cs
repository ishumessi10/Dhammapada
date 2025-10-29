using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using System.Collections;

public class Dodger : MonoBehaviour
{
    private StaminaManager staminaManager;
    public Key dodgeKeyCode = Key.Space;
    public float dodgeSpeed = 75f;
    public float dodgeDuration = 0.2f;
    public float staminaCost = 30f;

    private bool isDodging = false;

    private Mover mover;
    private Rigidbody rb;
    private KeyControl dodgeKey;

    void Start()
    {
        staminaManager= GetComponent<StaminaManager>();
        mover = GetComponent<Mover>();
        rb = GetComponent<Rigidbody>();
        dodgeKey = Keyboard.current[dodgeKeyCode];
    }

    void Update()
    {
        if (!isDodging && dodgeKey != null && dodgeKey.wasPressedThisFrame && staminaManager.currentStamina > staminaCost)
        {
            Vector3 dodgeDir = mover.CurrentMoveDirection;
            if (dodgeDir != Vector3.zero)
            {
                staminaManager.ConsumeStamina(staminaCost);
                StartCoroutine(DodgeRoutine(dodgeDir));
            }
        }
    }

    IEnumerator DodgeRoutine(Vector3 direction)
    {
        isDodging = true;

        mover.enabled = false;

        Vector3 dodgeVelocity = direction.normalized * dodgeSpeed;
        rb.linearVelocity = new Vector3(dodgeVelocity.x, rb.linearVelocity.y, dodgeVelocity.z);

        yield return new WaitForSeconds(dodgeDuration);

        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);

        mover.enabled = true;
        isDodging = false;
    }
}
