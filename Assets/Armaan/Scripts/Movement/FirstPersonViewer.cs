using UnityEngine;

public class FirstPersonViewer : MonoBehaviour
{
    public Camera playerCamera;
    public float normalFOV = 60f;
    public float sprintFOV = 75f;
    public float fovSmoothSpeed = 8f;
    public Transform head;
    public Sprinter playerSprinter;


    void Update()
    {
        float targetFOV = playerSprinter.isSprinting ? sprintFOV : normalFOV;
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, Time.deltaTime * fovSmoothSpeed);

        transform.position = head.transform.position;
        transform.rotation = head.rotation;
    }
}