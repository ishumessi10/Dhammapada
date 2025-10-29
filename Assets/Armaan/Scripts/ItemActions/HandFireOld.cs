using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class HandFireOld : MonoBehaviour
{
    public ParticleSystem bulletParticlePrefab;
    public ParticleSystem impactParticlePrefab;
    public float fireRate = 0.5f;
    public float raycastDistance = 100f;
    public float bulletSpeed = 100f;

    private float nextTimeToFire = 0f;
    private bool isMoving = false;
    private Vector3 originalPosition;
    private InputAction fireAction;
    private EquipManager equipManager;
    public int damage = 10;

    void Start()
    {
        originalPosition = transform.localPosition;
        fireAction = new InputAction(type: InputActionType.Button, binding: "<Mouse>/leftButton");
        fireAction.performed += ctx => OnFire();
        fireAction.Enable();
        equipManager = GetComponent<EquipManager>();
    }

    void OnDestroy()
    {
        if (fireAction != null)
        {
            fireAction.Disable();
            fireAction.Dispose();
        }
    }

    private void OnFire()
    {
        if (equipManager.equipped && !isMoving && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            FireBullet();
            StartCoroutine(MoveObject());
        }
    }

    private void FireBullet()
    {
        Vector3 bulletStartLocal = new Vector3(0.27f, -0.312f, 1.86f);
        Vector3 bulletStartWorld = transform.TransformPoint(bulletStartLocal);
        RaycastHit hit;
        bool didHit = Physics.Raycast(bulletStartWorld, transform.forward, out hit, raycastDistance);
        Vector3 targetPoint = didHit ? hit.point : bulletStartWorld + transform.forward * raycastDistance;
        if (bulletParticlePrefab != null)
        {
            Quaternion bulletRotation = Quaternion.LookRotation(targetPoint - bulletStartWorld);
            ParticleSystem bulletParticle = Instantiate(bulletParticlePrefab, bulletStartWorld, bulletRotation);
            bulletParticle.Play();
            StartCoroutine(MoveBullet(bulletParticle, targetPoint, didHit, hit));
        }
    }

    IEnumerator MoveBullet(ParticleSystem bullet, Vector3 targetPoint, bool didHit, RaycastHit hit)
    {
        while (Vector3.Distance(bullet.transform.position, targetPoint) > 0.1f)
        {
            bullet.transform.position = Vector3.MoveTowards(bullet.transform.position, targetPoint, bulletSpeed * Time.deltaTime);
            yield return null;
        }
        if (didHit)
        {
            if (impactParticlePrefab != null)
            {
                Quaternion impactRotation = Quaternion.LookRotation(hit.normal);
                ParticleSystem impactParticle = Instantiate(impactParticlePrefab, targetPoint, impactRotation);
                impactParticle.Play();
                Destroy(impactParticle.gameObject, impactParticle.main.duration);
            }

            if (hit.collider != null && hit.collider.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(damage);
                }
            }
        }
        Destroy(bullet.gameObject);
        yield break;
    }

    IEnumerator MoveObject()
    {
        isMoving = true;
        Vector3 startPosition = transform.localPosition;
        Vector3 targetPosition = new Vector3(startPosition.x, startPosition.y, startPosition.z - 0.10f);
        float elapsedTime = 0f;
        float moveDuration = 0.2f;
        while (elapsedTime < moveDuration)
        {
            transform.localPosition = Vector3.Lerp(startPosition, targetPosition, elapsedTime / moveDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = targetPosition;
        yield return new WaitForSeconds(0.05f);
        elapsedTime = 0f;
        while (elapsedTime < moveDuration)
        {
            transform.localPosition = Vector3.Lerp(targetPosition, originalPosition, elapsedTime / moveDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
        isMoving = false;
    }
}
