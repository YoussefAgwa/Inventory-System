using UnityEngine;

[CreateAssetMenu(menuName = "Inventory System/Consumable")]
public class ConsumableType : ItemType
{
    [Header("Consumable Stats")]
    public float healthAdded;
    public float manaAdded;
    public override ItemType GetItem(){return this;}
    public override MiscType GetMisc() {return null;}
    public override ToolItem GetTool() {return null;}
    public override ConsumableType GetConsumable() {return this;}
    
}