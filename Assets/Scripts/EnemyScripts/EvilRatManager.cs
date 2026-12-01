using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EvilRatManager : BaseEnemy
{

    //public bool canPickup;
    [SerializeField] protected GameObject hitbox;
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask ground;
    protected bool grounded;
    private void CheckGround()
    {
        // Raycast from the player's position downward
        if (Physics.Raycast(transform.position, Vector3.down, 5f, ground))
        {
            grounded = true;
        }
        else
        {
            grounded = false;
        }
     
    }
    protected override void Start()
    {        
        base.Start();
        isPickedUp = false;
        rb.isKinematic = false;
    }

    private void FixedUpdate()
    {
        Collider[] cols = gameObject.GetComponents<Collider>();
        CheckGround();
        if (grounded)
        {
            rb.isKinematic = false;
        }
    }
    public void Grabbed()
    {
        rb.isKinematic = false;
        agent.velocity = Vector3.zero;
        agent.enabled = false;
        rb.useGravity = false;
        isPickedUp = true;
    }
    protected override void Death()
    {
        
        if(!isDead && chatMessages)
            chat.PlayReaction( chatMessages.modeName , 10f);
        rb.useGravity = false;
        base.Death();
    }

    protected override void AttackBehavior()
    {
        if (animator != null && !isPickedUp)
            animator.SetInteger("EnemyState", (int)EnemyState.Attack);

        float distanceToTarget =
            Vector3.Distance(transform.position,
                             chaseTarget.position);

        if (distanceToTarget > attackRange)
        {
            currentState = EnemyState.Chase;
            canAttack = false;
            return;
        }

        if (canAttack)
        {
            agent.velocity = Vector3.zero;
            Instantiate(hitbox, attackPoint);

            canAttack = false;
        }
        Vector3 direction =
            chaseTarget.position - transform.position;

        direction.y = 0f;

        Quaternion lookRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            lookRotation,
            10f * Time.deltaTime);
    }
    

}
