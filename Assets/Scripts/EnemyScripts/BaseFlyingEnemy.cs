using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class BaseFlyingEnemy : BaseEnemy
{

    [SerializeField] protected float hoverOffset = 10f;
    [SerializeField] protected float projSpeed = 10f;
    [SerializeField] protected GameObject beeProj;
    [SerializeField] protected Transform attackSpawn;

    protected override void Start()
    {
        agent.baseOffset = hoverOffset;
        attackRange = attackRange + hoverOffset; //Compensates for hover height
        base.Start();
    }

    protected override IEnumerator Stunned()
    {
        Vector3 launchVelocity = agent.velocity;
        agent.baseOffset = 0f;
        agent.enabled = false;
        rb.useGravity = true;
        rb.isKinematic = true;
        rb.linearVelocity = launchVelocity;
        yield return new WaitForSeconds(stunDuration);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = false;
        rb.useGravity = false;
        agent.enabled = true;
        agent.baseOffset = hoverOffset;
        currentState = EnemyState.Chase;
        yield return null;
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
            StartCoroutine(BeeAttack());
            canAttack = false;
        }
    }


    protected virtual void ShootAttack(Vector3 dir)
    {
        GameObject bullet = Instantiate(beeProj,attackSpawn.position, attackSpawn.rotation);
        bullet.GetComponent<Rigidbody>().AddForce(dir * projSpeed, ForceMode.VelocityChange);
    }

    IEnumerator BeeAttack()
    {
        if (animator != null)
            animator.SetTrigger("Attack");
        Vector3 direction =
            (chaseTarget.position - transform.position).normalized;
        agent.velocity = Vector3.zero;
        agent.isStopped = true;
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        ShootAttack(direction);
        agent.isStopped = false;
    }

    protected override void Death()
    {
        Debug.Log("From Base Enemy: Im so dead, enemy type: " + enemyType);
        // agent.enabled = false;
        agent.velocity = Vector3.zero;
        isDead = true;
        enemySounds.Stop();
        GameController.instance.decreaseCurrEnemyCount(enemyType);
        if (blood != null)
            blood.SetActive(true);
        agent.enabled = false;
        if (animator != null)
            animator.SetInteger("EnemyState", (int)EnemyState.Death);
        agent.baseOffset = 0f;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        //GameController.instance.Decrease();
        Destroy(gameObject, 5);

    }

    protected float FlatDistanceToTarget()
    {
        Vector3 d = chaseTarget.position - transform.position;
        d.y = 0f;
        return d.magnitude;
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
                Debug.Log("Death");
                currentState = EnemyState.Death;
            }
        }
    }
}
