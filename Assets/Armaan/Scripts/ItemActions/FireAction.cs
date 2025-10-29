using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class FireAction : MonoBehaviour
{
    [Header("Damage & Rate")]
    public int damage = 10;
    public float fireRate = 0.5f;

    [Header("Bullet & Speed")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 100f;

    [Header("Aim Settings")]
    public float raycastDistance = 100f;

    [Tooltip("Drag your staff-tip (or any Transform) here for where bullets should spawn.")]
    public Transform spawnPoint;

    private float nextFireTime = 0f;
    private EquipManager equipManager;

    void Start()
    {
        equipManager = GetComponent<EquipManager>();
    }

    void Update()
    {
        if (equipManager.equipped
            && Mouse.current.leftButton.wasPressedThisFrame
            && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        // 1) determine spawn origin
        Vector3 origin;
        if (spawnPoint != null)
            origin = spawnPoint.position;
        else
            origin = transform.position + new Vector3(0f, 0.05f, 0f);

        // 2) aim direction and raycast
        Vector3 direction = Camera.main.transform.forward;
        Ray ray = new Ray(origin, direction);
        RaycastHit hit;
        Vector3 targetPoint = origin + direction * raycastDistance;
        GameObject hitObject = null;

        if (Physics.Raycast(ray, out hit, raycastDistance))
        {
            targetPoint = hit.point;
            hitObject = hit.collider.gameObject;
        }

        // 3) spawn bullet and move it
        GameObject bullet = Instantiate(bulletPrefab, origin, Quaternion.LookRotation(direction));
        StartCoroutine(MoveBullet(bullet, targetPoint, hitObject));
    }

    IEnumerator MoveBullet(GameObject bullet, Vector3 target, GameObject hitObject)
    {
        while (bullet && Vector3.Distance(bullet.transform.position, target) > 0.1f)
        {
            bullet.transform.position = Vector3.MoveTowards(
                bullet.transform.position,
                target,
                bulletSpeed * Time.deltaTime
            );
            yield return null;
        }

        if (bullet)
            Destroy(bullet);

        if (hitObject != null && hitObject.CompareTag("Enemy"))
        {
            var enemyHealth = hitObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(damage);
        }
    }
}
