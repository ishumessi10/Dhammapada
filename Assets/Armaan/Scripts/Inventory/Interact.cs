using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class Interact : MonoBehaviour
{
    public Camera playerCamera;
    public float detectionRange = 3f;
    public LayerMask interactableLayer;
    public TextMeshProUGUI text;
    public Key pickupKeyCode = Key.E;
    private KeyControl pickupKey;
    public InventorySystem inventorySystem;
    private string oldText;

    void Start()
    {
        text.gameObject.SetActive(false);
        pickupKey = Keyboard.current[pickupKeyCode];
        oldText = text.text;
    }

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, detectionRange, interactableLayer))
        {
            if (hit.collider.CompareTag("Interactable"))
            {
                text.gameObject.SetActive(true);
                InteractTextOverride o = hit.collider.gameObject.GetComponent<InteractTextOverride>();
                if (o != null)
                {
                    text.text = o.textOverride;
                }
                else
                {
                    text.text = oldText;
                }

                if (hit.collider.gameObject.transform != null)
                {
                    Vector3 screenPosition = Camera.main.WorldToScreenPoint(hit.collider.gameObject.transform.position + new Vector3(0f, hit.collider.gameObject.GetComponent<Collider>().bounds.size.y, 0f));
                    text.transform.position = screenPosition;
                }

                if (pickupKey.isPressed)
                {
                    InventoryItem inventoryItem = hit.collider.gameObject.GetComponent<InventoryItem>();
                    if (inventoryItem != null)
                    {
                        bool pickedUp = inventorySystem.AddItem(inventoryItem);
                        if (pickedUp)
                        {
                            Destroy(hit.collider.gameObject);
                        }
                    }
                }
            }
        }
        else
        {
            text.gameObject.SetActive(false);
        }
    }
}
