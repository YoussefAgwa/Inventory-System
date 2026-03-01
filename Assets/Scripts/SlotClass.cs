using System; // Required for [System.Serializable]

[System.Serializable] // Makes this class visible in the Inspector
public class SlotClass
{
  [UnityEngine.SerializeField]
  private ItemType item;
  [UnityEngine.SerializeField]
  private int quantity;

  // Constructor for creating a new slot with an item and quantity
  public SlotClass(ItemType _item, int _quantity)
  {
    item = _item;
    quantity = _quantity;
  }

  // Default constructor (important for [System.Serializable])
  public SlotClass()
  {
    item = null;
    quantity = 0;
  }

  public SlotClass(SlotClass slot)
  {
    this.item = slot.GetItem();
    this.quantity = slot.GetQuantity();

  }
  // Getter for ItemClass
  public ItemType GetItem()
  {
    return item;
  }

  // Getter for Quantity
  public int GetQuantity()
  {
    return quantity;
  }

  // Setter for adding quantity
  public void AddQuantity(int _quantity)
  {
    quantity += _quantity;
  }

  // Setter for subtracting quantity
  public void SubQuantity(int _quantity)
  {
    quantity -= _quantity;
  }
  public void AddItem(ItemType item, int quantity) { this.item = item; this.quantity = quantity; }
  public void Clear() { item = null; quantity = 0; }
}