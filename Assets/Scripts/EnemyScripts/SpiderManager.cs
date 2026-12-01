using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SpiderManager : BaseEnemy
{
    [SerializeField] protected float hoverOffset = 10f;
    [SerializeField] protected float projSpeed = 10f;
    [SerializeField] protected GameObject spiderProj;
    [SerializeField] protected Transform attackSpawn;
    protected bool grounded;
    private void CheckGround()
    {
        // Raycast from the player's position downward
        if (Physics.Raycast(transform.position, Vector3.down, 5f, groundMask))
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
        GameController.instance.increaseCurrEnemyCount();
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

    protected override void AttackBehavior()
    {
        if (animator != null)
            animator.SetInteger("EnemyStates", 2);
        Vector3 direction =
            (chaseTarget.position - transform.position).normalized;
        direction.y = 0f;

        Quaternion lookRotation =
            Quaternion.LookRotation(direction);



        if (!targetVisible)
        {
            if (lastSeenTimer <= targetMemoryTime)
            {
                currentState = EnemyState.Chase;
                ChaseTarget();
            }
            return;
        }

        float distanceToTarget =
            Vector3.Distance(transform.position,
                             chaseTarget.position);

        if (distanceToTarget > attackRange)
        {
            currentState = EnemyState.Chase;
            return;
        }


        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            lookRotation,
            10f * Time.deltaTime);


        if (canAttack)
        {
            StartCoroutine(SpiderAttack());
            canAttack = false;
        }
    }
    protected virtual void ShootAttack(Vector3 dir)
    {
        GameObject bullet = Instantiate(spiderProj, attackSpawn.position, attackSpawn.rotation);
        bullet.GetComponent<Rigidbody>().AddForce(dir * projSpeed, ForceMode.VelocityChange);
    }
    protected override void Death()
    {
        rb.useGravity = false;
        GameController.instance.decreaseCurrEnemyCount(enemyType);
        if (blood != null)
            blood.SetActive(true);
        agent.enabled = false;
        if (animator != null)
            animator.SetInteger("EnemyState", (int)EnemyState.Death);
        agent.baseOffset = 0f;
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        //GameController.instance.Decrease();
        Destroy(gameObject, 5);

    }
    protected override void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PlayerHitbox"))
        {
            if (currentHealth > 1 && currentState != EnemyState.Stunned)
            {
                Debug.Log("Hit once! Stun");
                currentState = EnemyState.Stunned;
                currentHealth--;
            }
            else
            {
                Debug.Log("Spider Death");
                currentState = EnemyState.Death;
            }
        }
    }

    IEnumerator SpiderAttack()
    {
        if (animator != null)
            animator.SetTrigger("Attack");
        Vector3 direction =
            (chaseTarget.position - transform.position).normalized;
        agent.velocity = Vector3.zero;
        agent.isStopped = true;
        yield return new WaitForSeconds(cooldown);
        ShootAttack(direction);
        agent.isStopped = false;
    }


}
