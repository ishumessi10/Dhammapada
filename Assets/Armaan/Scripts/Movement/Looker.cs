using UnityEngine;
using UnityEngine.InputSystem;

public class Looker : MonoBehaviour
{
    public Rigidbody playerRigidbody;
    public Transform headTransform;
    public float lookSensitivity = 2f;
    public float maxVerticalAngle = 80f; 

    private Vector2 lookInput;
    private float verticalRotation = 0f;

    void Update()
    {
        lookInput = Mouse.current.delta.ReadValue() * lookSensitivity * Time.deltaTime;

        Quaternion newRotation = playerRigidbody.rotation * Quaternion.Euler(0f, lookInput.x, 0f);
        playerRigidbody.MoveRotation(newRotation);

        verticalRotation -= lookInput.y;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxVerticalAngle, maxVerticalAngle);
        headTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }
}
