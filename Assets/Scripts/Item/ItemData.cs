using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Data/Item")]
public class ItemData : ScriptableObject
{
    public enum ItemType { Health, SpeedBoost, AttackBuff }
    
    public string itemName;
    public Sprite itemIcon;
    public ItemType itemType;
    public int value;
}