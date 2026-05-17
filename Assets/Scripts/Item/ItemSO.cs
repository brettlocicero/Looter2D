using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/Item/ItemSO")]
public class ItemSO : ScriptableObject
{
    [Header("Meta Data")]
    public string itemName;
    [TextArea] public string description;
    public Sprite icon;
}
