using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIInventoryItemSlot : MonoBehaviour
{
    public Image icon;
    public void SetSlot(InventoryItemData data, int slotNum)
    {
        // issue with putting this in Start()
        icon.sprite = data.icon;
        icon.transform.localScale = new Vector3(1f, 1f, 1f) * data.iconScale;

        // Transform textTransform = transform.Find("Label");
        // TextMeshProUGUI text = textTransform.GetComponent<TextMeshProUGUI>();
        // text.text = data.name;

        SetSlotNum(slotNum);

        SetInactive();
    }

    public void SetSlotNum(int num)
    {
        Transform slotNumTransform = transform.Find("Slot Number");
        TextMeshProUGUI slotNumText = slotNumTransform.GetComponent<TextMeshProUGUI>();
        slotNumText.text = num.ToString();
    }

    public void SetActive() 
    {
        transform.localScale = new Vector3(1.2f, 1.2f, 1.2f); 
    }

    public void SetInactive()
    {
        transform.localScale = new Vector3(1f, 1f, 1f); 
    }
}
