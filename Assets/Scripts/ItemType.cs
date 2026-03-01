using UnityEngine;

public abstract class ItemType : ScriptableObject
{
    public string ItemName;
    public Sprite ItemIcon;
    public bool isStackable;
    
    public abstract ItemType GetItem();
    public abstract MiscType GetMisc();
    public abstract ToolItem GetTool();
    public abstract ConsumableType GetConsumable();
    
}
