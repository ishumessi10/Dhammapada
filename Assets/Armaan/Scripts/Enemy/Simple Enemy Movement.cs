using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class SimpleEnemyMovement : MonoBehaviour
{
    [Header("Setup")]
    public NavMeshAgent agent;
    public Transform player;

    [Header("Patrol Settings")]
    public float walkPointRange = 10f;
    private Vector3 walkPoint;
    private bool walkPointSet = false;

    [Header("Chase & Attack Ranges")]
    public float sightRange = 15f;
    public float attackRange = 10f;
    
    [Header("Projectile Settings")]
    public GameObject projectilePrefab;  // used for both attacks
    public Transform shootPoint1;        // for Attack1
    public Transform shootPoint2;        // for Attack2
    public float throwForce = 15f;

    [Header("Attack Settings")]
    [Tooltip("Total seconds between Attack1 cycles")]
    public float attack1Interval = 5f;
    [Tooltip("Total seconds before Attack2 after the 5th Attack1")]
    public float attack2Interval = 20f;
    [Tooltip("Delay before Attack1 projectile spawns (seconds)")]
    public float attack1FireDelay = 3f;
    [Tooltip("Delay before Attack2 projectile spawns (seconds)")]
    public float attack2FireDelay = 5f;
    [Tooltip("Number of Attack1 shots before switching to Attack2")]
    public int attack1ShotsBeforeAttack2 = 5;
    [Tooltip("Vertical offset applied to target position for Attack2 (in world units)")]
    public float attack2HeightOffset = 0f;

    [Header("Animation")]
    public Animator animator;

    // internal flag to prevent overlapping sequences
    private bool isAttacking = false;

    private void Awake()
    {
        agent    = agent    ?? GetComponent<NavMeshAgent>();
        animator = animator ?? GetComponent<Animator>();
        if (player == null)
            player = GameObject.FindWithTag("Player")?.transform;
    }

    private void Update()
    {
        if (isAttacking)
            FacePlayer();

        float dist    = Vector3.Distance(transform.position, player.position);
        bool inSight  = dist <= sightRange;
        bool inAttack = dist <= attackRange;

        // hold movement if an attack animation is playing
        var state = animator.GetCurrentAnimatorStateInfo(0);
        if (state.IsName("Attack1") || state.IsName("Attack2"))
        {
            agent.isStopped    = true;
            animator.SetBool("isWalking", false);
            return;
        }

        if (!inSight && !inAttack)
        {
            agent.isStopped    = false;
            animator.SetBool("isWalking", true);
            Patrol();
        }
        else if (inSight && !inAttack)
        {
            agent.isStopped    = false;
            animator.SetBool("isWalking", true);
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped    = true;
            animator.SetBool("isWalking", false);
            if (!isAttacking)
            {
                isAttacking = true;
                StartCoroutine(AttackSequence());
            }
        }
    }

    private IEnumerator AttackSequence()
    {
        // Fire Attack1 shots
        for (int i = 0; i < attack1ShotsBeforeAttack2; i++)
        {
            FacePlayer();
            animator.SetTrigger("Attack1");
            yield return new WaitForSeconds(attack1FireDelay);
            StartCoroutine(SpawnThenFire(shootPoint1, shootPoint1.forward));

            float rest = attack1Interval - attack1FireDelay;
            if (rest > 0f)
                yield return new WaitForSeconds(rest);
        }

        // Then fire Attack2
        FacePlayer();
        animator.SetTrigger("Attack2");
        yield return new WaitForSeconds(attack2FireDelay);
        if (player != null && shootPoint2 != null)
        {
            // compute a target slightly above the player
            Vector3 elevatedTarget = player.position + Vector3.up * attack2HeightOffset;
            Vector3 dir = (elevatedTarget - shootPoint2.position).normalized;
            StartCoroutine(SpawnThenFire(shootPoint2, dir));
        }

        float rest2 = attack2Interval - attack2FireDelay;
        if (rest2 > 0f)
            yield return new WaitForSeconds(rest2);

        isAttacking = false;
    }

    // Spawns projectile, waits 1s, then adds force
    private IEnumerator SpawnThenFire(Transform origin, Vector3 direction)
    {
        if (projectilePrefab == null || origin == null)
            yield break;

        // 1) Instantiate as a child, but force its rotation to point at 'direction'  
        var proj = Instantiate(
            projectilePrefab,
            origin.position,
            Quaternion.LookRotation(direction),
            origin    // parent so it follows the muzzle while charging
        );
        // zero out its local offset so it sits exactly at the origin
        proj.transform.localPosition = Vector3.zero;
        proj.transform.localRotation = Quaternion.identity;

        if (!proj.TryGetComponent<Rigidbody>(out var rb))
            yield break;

        // 2) Charge time
        yield return new WaitForSeconds(1f);

        // 3) Un‑parent and fire along the same vector you passed in
        proj.transform.SetParent(null, worldPositionStays: true);
        rb.AddForce(direction * throwForce, ForceMode.Impulse);
    }

    private void FacePlayer()
    {
        if (player == null)
            return;
        Vector3 dir = (player.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(dir);
    }

    private void Patrol()
    {
        if (!walkPointSet) SearchWalkPoint();
        if (walkPointSet) agent.SetDestination(walkPoint);
        if (walkPointSet && Vector3.Distance(transform.position, walkPoint) < 1f)
            walkPointSet = false;
    }

    private void SearchWalkPoint()
    {
        Vector3 offset = new Vector3(
            Random.Range(-walkPointRange, walkPointRange),
            0f,
            Random.Range(-walkPointRange, walkPointRange)
        );
        if (NavMesh.SamplePosition(
                transform.position + offset,
                out NavMeshHit hit,
                1f, NavMesh.AllAreas))
        {
            walkPoint    = hit.position;
            walkPointSet = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}