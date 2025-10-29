using UnityEngine;

[CreateAssetMenu(menuName = "Inventory Item Data")]
public class InventoryItemData : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
    public GameObject prefab;
    public bool notDroppable;
    public Vector3 equippedPos;
    public Vector3 equippedRotation = new Vector3(0f, 0f, 0f);
    public float iconScale = 1f;
    public float equippedScaleMultiplier = 1f;
}
