// HandFire.cs
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(EquipManager))]
public class HandFire : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public ParticleSystem impactParticlePrefab;
    public Transform spawnPoint;
    public int damage = 25;

    [Header("Fire Rate & Speed")]
    public float fireRate = 0.5f;
    public float bulletSpeed = 100f;

    [Header("Recoil")]
    public float recoilDistance = 0.1f;
    public float recoilDuration = 0.2f;

    [Tooltip("Which slot index is the hand? (0 = slot 1)")]
    public int handSlotIndex = 0;

    EquipManager equipManager;
    InputAction fireAction;
    float nextFireTime;
    Vector3 origLocalPos;
    bool isRecoiling;

    void Awake()
    {
        equipManager = GetComponent<EquipManager>();
        origLocalPos = transform.localPosition;

        // create but don’t enable yet
        fireAction = new InputAction(binding: "<Mouse>/leftButton", type: InputActionType.Button);
        fireAction.performed += _ => TryFire();
    }

    void OnEnable()
    {
        fireAction?.Enable();
    }

    void OnDisable()
    {
        fireAction?.Disable();
    }

    void OnDestroy()
    {
        fireAction?.Dispose();
    }

    void Update()
    {
        // show this hand only if nothing else is equipped or if it’s your slot
        bool noWeapon = !equipManager.equipped;
        bool isHand = equipManager.equipped && equipManager.inventoryIndex == handSlotIndex;
        gameObject.SetActive(noWeapon || isHand);
    }

    void TryFire()
    {
        if (!gameObject.activeInHierarchy) return;
        if (Time.time < nextFireTime || isRecoiling) return;

        nextFireTime = Time.time + fireRate;
        FireBullet();
        StartCoroutine(RecoilRoutine());
    }

    // inside HandFire.cs
    void FireBullet()
    {
        // 1) use the camera’s forward as your bullet direction
        Vector3 dir = Camera.main.transform.forward;

        // 2) pick your origin—either the assigned spawnPoint or fallback
        Vector3 origin;
        if (spawnPoint != null)
        {
            origin = spawnPoint.position;
        }
        else
        {
            Debug.LogWarning("HandFire: spawnPoint not assigned; defaulting to camera");
            origin = Camera.main.transform.position + dir * 0.5f;
        }

        // 3) instantiate looking down dir
        var bullet = Instantiate(bulletPrefab, origin, Quaternion.LookRotation(dir));

        // 4) pass VFX + damage
        var bb = bullet.GetComponent<BulletBehavior>();
        if (bb != null)
        {
            bb.impactPrefab = impactParticlePrefab;
            bb.damage = damage;
            bullet.tag = "Projectile";
        }

        // 5) fire with rb.velocity (not linearVelocity)
        var rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearVelocity = dir * bulletSpeed;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        Destroy(bullet, 5f);
    }


    IEnumerator RecoilRoutine()
    {
        isRecoiling = true;
        Vector3 back = origLocalPos + Vector3.back * recoilDistance;
        float t = 0f;

        // move back
        while (t < recoilDuration)
        {
            transform.localPosition = Vector3.Lerp(origLocalPos, back, t / recoilDuration);
            t += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = back;

        // move forward
        t = 0f;
        while (t < recoilDuration)
        {
            transform.localPosition = Vector3.Lerp(back, origLocalPos, t / recoilDuration);
            t += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = origLocalPos;

        isRecoiling = false;
    }
}
