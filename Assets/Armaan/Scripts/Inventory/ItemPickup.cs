using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class ItemPickup : MonoBehaviour
{
    public Camera playerCamera;
    public float detectionRange = 3f;
    public LayerMask interactableLayer;
    public TextMeshProUGUI pickupText; 
    public Vector3 textOffset = new Vector3(0, 1f, 0);
    public Key pickupKeyCode = Key.E;
    private KeyControl pickupKey;
    public InventorySystem inventorySystem;

    void Start()
    {
       pickupText.gameObject.SetActive(false);
       pickupKey = Keyboard.current[pickupKeyCode];
    }

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, detectionRange, interactableLayer))
        {
            if (hit.collider.CompareTag("Interactable"))
            {
                pickupText.gameObject.SetActive(true);
                if (hit.collider.gameObject.transform != null)
                {
                    Vector3 screenPosition = Camera.main.WorldToScreenPoint(hit.collider.gameObject.transform.position + textOffset);
                    pickupText.transform.position = screenPosition;
                }

                if (pickupKey.isPressed)
                {
                    InventoryItem inventoryItem = hit.collider.gameObject.GetComponent<InventoryItem>(); 
                    if (inventoryItem != null) 
                    {
                        bool pickedUp = inventorySystem.AddItem(inventoryItem);
                        if (pickedUp) {
                            Destroy(hit.collider.gameObject); 
                        }
                    }
                }
            }
        }
        else
        {
            pickupText.gameObject.SetActive(false);
        }
    }
}
