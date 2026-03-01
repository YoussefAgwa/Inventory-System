using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    [SerializeField]
    private GameObject itemCursor;
    [SerializeField]
    private GameObject slotHolder;
    [SerializeField]
    private GameObject hotBarHolder;
    [SerializeField]
    private SlotClass[] startingitems;
    public ItemType selectedItem;
    public ItemType itemToAdd;
    public ItemType itemToDelete;
    public GameObject selectBorder;
    public int selectedItemIndex;
    private GameObject[] slots;
    private SlotClass[] itemsArr;
    private GameObject[] hotBarSlots;

    private SlotClass originalSlot;
    private SlotClass movingSlot;
    private SlotClass carrySlot;
    bool isMovingItem;

    void Start()
    {
        slots = new GameObject[slotHolder.transform.childCount];
        itemsArr = new SlotClass[slots.Length];
        hotBarSlots = new GameObject[hotBarHolder.transform.childCount];
        for (int i = 0; i < hotBarHolder.transform.childCount; i++)
        {
            hotBarSlots[i] = hotBarHolder.transform.GetChild(i).gameObject;
        }

        for (int i = 0; i < itemsArr.Length; i++)
        {
            itemsArr[i] = new SlotClass();
        }
        for (int i = 0; i < startingitems.Length; i++)
        {
            itemsArr[i] = startingitems[i];
        }

        for (int i = 0; i < slotHolder.transform.childCount; i++)
        {
            slots[i] = slotHolder.transform.GetChild(i).gameObject;
        }

        RefreshUI();

        Add(itemToAdd, 1);
        Remove(itemToDelete);

    }

    void Update()
    {
        itemCursor.SetActive(isMovingItem);
        itemCursor.transform.position = Input.mousePosition;
        if (isMovingItem)
        {
            itemCursor.GetComponent<Image>().sprite = movingSlot.GetItem().ItemIcon;
        }
        if (Input.GetMouseButtonDown(0))
        {
            if (isMovingItem)
            {
                Debug.Log(movingSlot.GetQuantity());
                EndDraggingItem();
            }
            else
            {
                StartDraggingItem();
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            if (isMovingItem)
            {
                DropOneItem();
            }
            else
            {
                SplitStack();
            }
        }
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            Debug.Log(Input.GetAxis("Mouse ScrollWheel"));
            selectedItemIndex = Mathf.Clamp(selectedItemIndex + 1, 0, hotBarSlots.Length - 1);
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            Debug.Log(Input.GetAxis("Mouse ScrollWheel"));
            selectedItemIndex = Mathf.Clamp(selectedItemIndex - 1, 0, hotBarSlots.Length - 1);
        }
        selectBorder.transform.position = hotBarSlots[selectedItemIndex].transform.position;
        selectedItem = itemsArr[selectedItemIndex + hotBarSlots.Length * 2].GetItem();
    }



    #region "Inventory Utilities"


    public bool Add(ItemType item, int quantity)
    {
        SlotClass slot = Contains(item);
        if (slot != null && item.GetItem().isStackable)
        {
            slot.AddQuantity(quantity); /////
        }
        else
        {
            for (int i = 0; i < itemsArr.Length; i++)
            {
                if (itemsArr[i].GetItem() == null)
                {
                    itemsArr[i].AddItem(item, quantity);
                    break;
                }
            }
        }
        RefreshUI();
        return true;
    }

    public bool Remove(ItemType item)
    {
        SlotClass tempSlot = Contains(item);

        if (tempSlot != null)
        {
            if (tempSlot.GetQuantity() > 1)
            {
                tempSlot.SubQuantity(1);
            }
            else
            {
                int removeIndex = 0;
                for (int i = 0; i < itemsArr.Length; i++)
                {
                    if (itemsArr[i].GetItem() == item)
                    {
                        removeIndex = i;
                        break;
                    }
                }
                itemsArr[removeIndex].Clear();
            }
            RefreshUI();
            return true;
        }
        return false;
    }

    public void RefreshUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            try
            {
                slots[i].transform.GetChild(0).GetComponent<Image>().enabled = true;
                slots[i].transform.GetChild(0).GetComponent<Image>().sprite = itemsArr[i].GetItem().ItemIcon;
                if (itemsArr[i].GetItem().isStackable)
                {
                    slots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = itemsArr[i].GetQuantity() + "";
                }
                else
                {
                    slots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "";
                }
            }
            catch
            {
                slots[i].transform.GetChild(0).GetComponent<Image>().enabled = false;
                slots[i].transform.GetChild(0).GetComponent<Image>().sprite = null;
                slots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "";

            }
        }
        RefreshHotBar();
    }
    public void RefreshHotBar()
    {
        for (int i = 0; i < hotBarSlots.Length; i++)
        {
            try
            {
                hotBarSlots[i].transform.GetChild(0).GetComponent<Image>().enabled = true;
                hotBarSlots[i].transform.GetChild(0).GetComponent<Image>().sprite = itemsArr[i + hotBarSlots.Length * 2].GetItem().ItemIcon;
                if (itemsArr[i + hotBarSlots.Length * 2].GetItem().isStackable)
                {
                    hotBarSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = itemsArr[i + hotBarSlots.Length * 2].GetQuantity() + "";
                }
                else
                {
                    hotBarSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "";
                }
            }
            catch
            {
                hotBarSlots[i].transform.GetChild(0).GetComponent<Image>().enabled = false;
                hotBarSlots[i].transform.GetChild(0).GetComponent<Image>().sprite = null;
                hotBarSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "";

            }
        }
    }
    private SlotClass Contains(ItemType item)
    {
        for (int i = 0; i < itemsArr.Length; i++)
        {
            if (itemsArr[i].GetItem() == item)
            {
                return itemsArr[i];
            }
        }
        return null;
    }

    #endregion

    #region "Drag & Drop"
    public SlotClass GetClickedSlotClass()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (Vector2.Distance(slots[i].transform.position, Input.mousePosition) < 32)
            {
                return itemsArr[i];
            }
        }
        return null;
    }


    public bool StartDraggingItem()
    {
        originalSlot = GetClickedSlotClass();
        if (originalSlot == null || originalSlot.GetItem() == null)
        {
            return false;
        }

        movingSlot = new SlotClass(originalSlot);
        originalSlot.Clear();
        isMovingItem = true;
        RefreshUI();
        return true;
    }
    public bool EndDraggingItem()
    {
        originalSlot = GetClickedSlotClass();
        if (originalSlot == null)
        {
            Add(movingSlot.GetItem(), movingSlot.GetQuantity());
            movingSlot.Clear();
        }
        else
        {
            if (originalSlot.GetItem() != null)
            {
                if (originalSlot.GetItem() == movingSlot.GetItem())
                {
                    if (originalSlot.GetItem().isStackable)
                    {
                        originalSlot.AddQuantity(movingSlot.GetQuantity());
                        movingSlot.Clear();
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    carrySlot = new SlotClass(originalSlot); //a = b
                    originalSlot.AddItem(movingSlot.GetItem(), movingSlot.GetQuantity()); //b = c
                    movingSlot.AddItem(carrySlot.GetItem(), carrySlot.GetQuantity());    //a = c
                    RefreshUI();
                    return true;
                }
            }
            else
            {
                originalSlot.AddItem(movingSlot.GetItem(), movingSlot.GetQuantity());
                movingSlot.Clear();
            }
        }
        isMovingItem = false;
        RefreshUI();
        return true;
    }
    #endregion
    #region "Spiliting"
    public bool SplitStack()
    {
        originalSlot = GetClickedSlotClass();
        if (originalSlot == null && originalSlot.GetItem() == null)
            return false;
        if (originalSlot.GetItem().isStackable && originalSlot.GetQuantity() >= 2)
        {
            movingSlot = new SlotClass(originalSlot.GetItem(), Mathf.CeilToInt(originalSlot.GetQuantity() / 2));
            originalSlot.SubQuantity(movingSlot.GetQuantity());
            isMovingItem = true;
            RefreshUI();
            return true;
        }
        return false;
    }
    public bool DropOneItem()
    {
        originalSlot = GetClickedSlotClass();
        if (originalSlot == null)
            return false;

        if (originalSlot.GetItem() != null && originalSlot.GetItem() != movingSlot.GetItem())
            return false;

        movingSlot.SubQuantity(1);

        if (originalSlot.GetItem() != null && originalSlot.GetItem() == movingSlot.GetItem())
            originalSlot.AddQuantity(1);
        else
            originalSlot.AddItem(movingSlot.GetItem(), 1);

        if (movingSlot.GetQuantity() < 1)
        {
            movingSlot.Clear();
            isMovingItem = false;
        }
        else
            isMovingItem = true;

        RefreshUI();
        return true;
    }
    #endregion
}



