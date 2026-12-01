using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SpiderProjectile : AttackHitbox
{
    private PlayerStatusEffectTracker _playerStatus;
    public GameObject webTrap;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {

        base.Start();
        StartCoroutine(SpawnWebTrap());
    }
    protected override void OnTriggerStay(Collider other)
    {
        if(other.tag == "Player")
        {
            _playerStatus = other.GetComponent<PlayerStatusEffectTracker>();
            _playerStatus.AddToStatus(PlayerStatusEffectTracker.StatusEffect.TRAPPED, 50f);
            Destroy(gameObject);
        }
    }

    protected virtual void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Untagged"))
        {
            Debug.Log("Hit Ground");
            SpawnTrap();
        }
    }

    IEnumerator SpawnWebTrap()
    {
        yield return new WaitForSeconds(duration);
        SpawnTrap();
    }

    private void SpawnTrap()
    {
        if(webTrap != null)
        {
            GameObject trap = Instantiate(webTrap);
            trap.transform.SetPositionAndRotation(gameObject.transform.position, gameObject.transform.rotation);
            Destroy(gameObject);
        }
    }
}
