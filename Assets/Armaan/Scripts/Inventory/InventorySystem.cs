using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public int maxSlots = 5;
    public List<InventoryItem> inventory;
    public GameObject itemSlot;
    public Transform inventoryBar;

    int equipped_i = -1;
    private GameObject equippedObj;
    public KeyCode dropKeyCode = KeyCode.Q;
    public GameObject baseWeaponPrefab;
    private Camera mainCamera;

    private void Awake()
    {
        inventory = new List<InventoryItem>();

        GameObject baseWeapon = Instantiate(baseWeaponPrefab);
        AddItem(baseWeapon.GetComponent<InventoryItem>());
        Destroy(baseWeapon);

        mainCamera = Camera.main;
    }

    void Start()
    {
        UIInventoryItemSlot[] slots = inventoryBar.GetComponentsInChildren<UIInventoryItemSlot>();
        Equip(0, slots[0]);
    }

    public bool AddItem(InventoryItem item)
    {
        if (inventory.Count < maxSlots)
        {
            inventory.Add(item);
            DrawInventorySlot(item.data);
            return true;
        }

        return false;
    }

    private void DrawInventorySlot(InventoryItemData data)
    {
        GameObject obj = Instantiate(itemSlot);
        obj.transform.SetParent(inventoryBar, false);

        UIInventoryItemSlot slot = obj.GetComponent<UIInventoryItemSlot>();
        slot.SetSlot(data, inventory.Count);
    }

    private void CheckEquip()
    {
        if (inventory.Count > 0)
        {
            if (equipped_i != -1)
            {
                UIInventoryItemSlot[] slots = inventoryBar.GetComponentsInChildren<UIInventoryItemSlot>();
                slots[equipped_i].SetActive();
            }

            for (KeyCode key = KeyCode.Alpha1; key <= KeyCode.Alpha9; key++)
            {
                int pressed = key - KeyCode.Alpha0;
                if (Input.GetKeyDown(key) && pressed <= inventory.Count)
                {
                    UIInventoryItemSlot[] slots = inventoryBar.GetComponentsInChildren<UIInventoryItemSlot>();
                    if (equipped_i >= 0)
                    {
                        Unequip(slots[equipped_i]);
                    }

                    if (pressed - 1 != equipped_i)
                    {
                        equipped_i = pressed - 1;
                        Equip(equipped_i, slots[equipped_i]);
                    }
                    else
                    {
                        equipped_i = -1;
                        equippedObj = null;
                    }
                }
            }

            if (equipped_i != -1 && Input.GetKeyDown(dropKeyCode) && !equippedObj.GetComponent<InventoryItem>().data.notDroppable)
            {
                DropCurrentItem(equipped_i);
            }
        }
    }

    public void Update()
    {
        CheckEquip();
    }

    public void DeleteItem(int i)
    {
        UIInventoryItemSlot[] slots = inventoryBar.GetComponentsInChildren<UIInventoryItemSlot>();
        for (int j = equipped_i + 1; j < inventory.Count; j++)
        {
            slots[j].SetSlotNum(j);
        }
        Destroy(equippedObj);
        Destroy(slots[equipped_i].gameObject);
        inventory.RemoveAt(i);

        if (equipped_i == inventory.Count)
        {
            equipped_i -= 1;
        }

        if (inventory.Count == 0)
        {
            equipped_i = -1;
            equippedObj = null;
        }

        if (equipped_i != -1)
        {
            Equip(equipped_i, slots[equipped_i]);
        }

    }

    private void DropCurrentItem(int i)
    {
        GameObject droppedItem = Instantiate(inventory[i].data.prefab);
        droppedItem.transform.SetParent(null); // put dropped obj in map
        droppedItem.transform.localPosition = transform.localPosition + -(transform.forward * 1.5f);

        DeleteItem(i);
    }

    private void Unequip(UIInventoryItemSlot slot)
    {
        slot.SetInactive();
        Destroy(equippedObj);
        equippedObj = null;
    }

    private void Equip(int i, UIInventoryItemSlot slot)
    {
        equipped_i = i;
        GameObject item = Instantiate(inventory[i].data.prefab);
        equippedObj = item;
        item.tag = "Untagged";
        item.transform.SetParent(mainCamera.transform, false);
        item.transform.localPosition = inventory[i].data.equippedPos;
        item.transform.localRotation = Quaternion.Euler(inventory[i].data.equippedRotation);
        item.transform.localScale *= inventory[i].data.equippedScaleMultiplier;

        EquipManager em = item.GetComponent<EquipManager>();
        em.equipped = true;
        em.player = gameObject;
        em.inventoryIndex = i;

        // item should be able to go through anything
        Destroy(item.GetComponent<Rigidbody>());
        Destroy(item.GetComponent<SphereCollider>());

        slot.SetActive();
    }
}
