using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class WebTrap : BaseTrap
{
    public GameObject trapEffect; 

    private PlayerStatusEffectTracker _playerStatus;

    private bool spawnedClosedTrap = false;


    protected override void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            trapActive = true;
            player = col.gameObject;
            _playerStatus = player.GetComponent<PlayerStatusEffectTracker>();
            if (!spawnedClosedTrap)
            {
                StartCoroutine(TrapPlayer());
                _playerStatus.AddToStatus(PlayerStatusEffectTracker.StatusEffect.TRAPPED, 50f);
                GameController.instance.DecreaseViewerRetention(1f);
                spawnedClosedTrap = true;
                Destroy(this.gameObject, duration);
            }
            gameObject.GetComponent<MeshRenderer>().enabled = false;
        }
    }

    private void Start()
    {
        Destroy(this.gameObject, 20f);
    }
}
