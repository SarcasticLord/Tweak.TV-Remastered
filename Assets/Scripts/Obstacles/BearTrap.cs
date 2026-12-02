using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BearTrap : BaseTrap
{
    public GameObject closedTrap;
    public GameObject trapEffect; 
    private bool isBroken;
    private PlayerStatusEffects _effects;
    private PlayerStatusEffectTracker _playerStatus;

    private bool spawnedClosedTrap = false;
    public GameObject brokenObject;
    AudioSource audioSource;
    protected GameObject trap;




    protected override void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            trapActive = true;
            player = col.gameObject;
            _effects = player.GetComponent<PlayerStatusEffects>();
            _playerStatus = player.GetComponent<PlayerStatusEffectTracker>();
            if (!spawnedClosedTrap)
            {
                StartCoroutine(TrapPlayer());
                _playerStatus.AddToStatus(PlayerStatusEffectTracker.StatusEffect.TRAPPED, 100f);
                _effects.trappedEffect = trapEffect;
                trap = Instantiate(closedTrap, gameObject.transform.position, gameObject.transform.rotation);
                GameController.instance.DecreaseViewerRetention(1f);
                spawnedClosedTrap = true;
                Destroy(trap, duration + 1f);
                Destroy(this.gameObject, duration + 1f);
            }
            gameObject.GetComponent<MeshRenderer>().enabled = false;
        }
        if (col.CompareTag("PlayerHitbox"))
        {
            
            BreakBearTrap();
        }
    }

    void BreakBearTrap()
    {
        if(isBroken){return;}
        isBroken=true;
        if (trapActive)
        {
            FreePlayerEarly();
            Destroy(trap);
        }
        GameObject brokenTrap = Instantiate(brokenObject, transform.position, transform.rotation);
        
        Destroy(brokenTrap, 3f);
        Destroy(gameObject);

    }

    protected override void FixedUpdate()
    {

    }

    

}
