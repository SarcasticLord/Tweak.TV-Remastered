using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerInventoryManager : MonoBehaviour
{
    public InputActionReference itemSelect;

    public List<GameObject> items = new List<GameObject>();
    public List<GameObject> itemSlots = new List<GameObject>();
    public int maxItems = 3;
    private int selectedItem;

    public GameObject hotbar;

    public GameObject itemSlotPrefab;

    public Sprite emptySlot;


    private void OnEnable()
    {
        itemSelect.action.performed += OnSelectItem;
        itemSelect.action.canceled += OnSelectItem;
    }

    private void OnDisable()
    {
        itemSelect.action.performed -= OnSelectItem;
        itemSelect.action.canceled -= OnSelectItem;
    }

    private void Awake()
    {

        if (itemSlotPrefab != null)
        {
            for (int i = 0; i < maxItems - 1; i++)
            {
                GameObject newSlot = Instantiate(itemSlotPrefab);
                newSlot.transform.parent = hotbar.transform;
            }

            foreach (Transform slot in hotbar.transform)
            {
                Image slotIcon = slot.transform.GetChild(0).GetComponent<Image>();
                slotIcon.sprite = emptySlot;
                itemSlots.Add(slot.gameObject);
            }
        }
    }

    private void Update()
    {
        UpdateSelection();
    }


    // Single place that applies the selection. Item i and slot i always share the same index,
    // so exactly one item and the matching slot are selected at a time.
    private void UpdateSelection()
    {
        // Remove destroyed entries and keep the selected index valid
        items.RemoveAll(i => i == null);
        selectedItem = items.Count == 0 ? 0 : Mathf.Clamp(selectedItem, 0, items.Count - 1);

        // Items: only the selected one is flagged and active
        for (int i = 0; i < items.Count; i++)
        {
            bool isSelected = i == selectedItem;

            BaseItem itemScript = items[i].GetComponent<BaseItem>();
            if (itemScript != null)
                itemScript.isSelected = isSelected;

            // Only toggle when it actually changes, so OnEnable/OnDisable don't fire every frame
            if (items[i].activeSelf != isSelected)
                items[i].SetActive(isSelected);
        }

        // Slots: icon matches the item at the same index, highlight only on the selected slot.
        // Slots past the end of the list are reset, so no slot keeps a stale icon or highlight.
        for (int i = 0; i < itemSlots.Count; i++)
        {
            Image slotIcon = itemSlots[i].transform.GetChild(0).GetComponent<Image>();
            Image selected = itemSlots[i].transform.GetChild(1).GetComponent<Image>();

            bool hasItem = i < items.Count;

            if (hasItem)
            {
                ItemData itemData = items[i].GetComponent<BaseItem>().itemData;
                slotIcon.enabled = true;
                slotIcon.sprite = itemData.icon;
            }
            else
            {
                slotIcon.sprite = emptySlot;
            }

            selected.enabled = hasItem && i == selectedItem;
        }
    }


    //Switches betweens items
    private void OnSelectItem(InputAction.CallbackContext select)
    {
        if (select.ReadValueAsButton())
        {
            CycleItems();
        }
    }

    public void Drop(GameObject droppedItem)
    {
        int itemIndex = items.IndexOf(droppedItem);
        Debug.Log(itemIndex);

        if (itemIndex >= 0 && itemIndex < itemSlots.Count)
        {
            Image slotIcon = itemSlots[itemIndex].transform.GetChild(0).GetComponent<Image>();
            Image selected = itemSlots[itemIndex].transform.GetChild(1).GetComponent<Image>();
            slotIcon.sprite = emptySlot;
            selected.enabled = false;
        }

        RefreshHUDInventory();
    }


    public void CycleItems()
    {
        if (items.Count > 0)
        {
            selectedItem++;
            //ensures selected item stays in range of items in inventoryem
            if (selectedItem >= items.Count)
            {
                selectedItem = 0;
            }
            Debug.Log(selectedItem);
            UpdateSelection();
        }
    }


    public void RefreshHUDInventory()
    {
        UpdateSelection();
    }
}
