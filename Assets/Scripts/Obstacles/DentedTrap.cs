using System.Collections;
using UnityEngine;

public class DentedTrap : BearTrap
{
    public bool isClosedVariant;
    public float invincibleFor;
    bool canBeBroken;

    void Start()
    {
        
        StartCoroutine(nameof(ProtectFromBatMomentarily));
    }

    protected override IEnumerator ProtectFromBatMomentarily()
    {
        yield return new WaitForSeconds(invincibleFor);
        canBeBroken=true;
    }

    // protected override IEnumerator TrapPlayer()
    // {
    //     //if(isClosedVariant){yield return null;}
    //     //else{}
    //     //yield return null;
    //     yield return base.TrapPlayer();Debug.Log("active");
    // }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void BreakBearTrap()
    {
        if(isBroken && !canBeBroken){return;}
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
}
