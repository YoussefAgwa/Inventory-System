using UnityEngine;

[CreateAssetMenu(menuName = "Inventory System/Tool")]
public class ToolItem : ItemType
{
  [Header("Tool Stats")]

  public ToolType toolType;
  public enum ToolType
  {
    Axe,
    Weapon,
    Pickaxe,
  }
  public override ItemType GetItem() { return this; }
  public override ToolItem GetTool() { return this; }
  public override MiscType GetMisc() { return null; }
  public override ConsumableType GetConsumable() { return null; }

}