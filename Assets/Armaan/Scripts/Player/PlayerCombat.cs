using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public int damage = 25;
    public float attackRange = 1.5f;
    public LayerMask enemyLayers;      // your “Enemy” layer

    [Header("References")]
    public Transform attackPoint;      // a child at the tip of the katana
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (attackPoint == null)
            Debug.LogError("AttackPoint not assigned on " + name);
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
            PerformAttack();
    }

    void PerformAttack()
    {
        // 1) Play the swing
        animator.SetTrigger("attack");

        // 2) Find all colliders in range
        Collider[] hits = Physics.OverlapSphere(
            attackPoint.position,
            attackRange,
            enemyLayers
        );

        // 3) Damage whichever enemy type we hit
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<EnemyHealth>(out var h))
            {
                h.TakeDamage(damage);
                continue;
            }
            if (hit.TryGetComponent<EnemyAiTutorial>(out var ai))
            {
                ai.TakeDamage(damage);
            }
        }
    }

    // visualize the sphere in the Scene view
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}