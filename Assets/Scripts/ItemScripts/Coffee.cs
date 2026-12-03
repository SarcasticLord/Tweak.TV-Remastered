using System;
using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Coffee : BaseItem
{
    // public Vector3 drinkingPos;
    // private PlayerStatusEffects statusEffects;
    // public float duration = 15f;
    private int uses;
    // public bool isCaffeinated = false; TODO: move to status effect tracker
    // public CinemachineCamera cam;
    // public float storedFOV;
    // public float caffeinatedFOV = 90f;
    private PlayerStatusEffectTracker tracker; 

    protected override void Start()
    {
        base.Start();
        tracker = inventory.GetComponentInChildren<PlayerStatusEffectTracker>();
        uses = itemData.uses;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        
        if(uses <= 0)
        {
            playerInventory.items.Remove(gameObject);
            playerInventory.CycleItems();
            inInventory = false;
            Destroy(gameObject);
        }
    }
    protected override void OnUseItem(InputAction.CallbackContext use)
    {
        if(uses > 0 && !tracker.caffeinated && isSelected)
        {
            // StartCoroutine(Caffeinated());
            tracker.AddToStatus(PlayerStatusEffectTracker.StatusEffect.CAFFEINATED, 0);
            uses--;
            
        }
    }
}