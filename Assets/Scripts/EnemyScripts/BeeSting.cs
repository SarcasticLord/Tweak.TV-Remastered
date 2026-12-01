using System;
using UnityEngine;

public class BeeSting : AttackHitbox
{
    public PlayerStatusEffectTracker playerStatusTracker;
    public float beeStingStrength = 55.0f;

    protected override void Start()
    {
        base.Start();
    }
    protected void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerStatusTracker = other.gameObject.GetComponent<PlayerStatusEffectTracker>();
            playerStatusTracker.AddToStatus(PlayerStatusEffectTracker.StatusEffect.POISONED, beeStingStrength);
            Destroy(gameObject);
        }
        //Debug.Log(other.tag.ToString() + " attacked. Decreasing views...");

        //For projectiles touching anything other than target tags
        if ((other.gameObject.layer.ToString() == "Ground") && groundDestroy)
        {
            Destroy(gameObject);
        }
    }
}
