using UnityEngine;

[CreateAssetMenu(menuName = "Inventory System/Misc")]
public class MiscType : ItemType
{
  public override ItemType GetItem() { return this; }
  public override ToolItem GetTool() { return null; }
  public override MiscType GetMisc() { return this; }
  public override ConsumableType GetConsumable() { return null; }

}