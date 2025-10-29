// BulletBehavior.cs
using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class BulletBehavior : MonoBehaviour
{
    [Tooltip("Drag in your impact particle prefab here (the root GameObject).")]
    public ParticleSystem impactPrefab;

    [Tooltip("Damage to deal on hit.")]
    public int damage = 25;

    // prevent double-spawns if OnCollisionEnter fires twice
    bool _hasCollided = false;

    void OnCollisionEnter(Collision collision)
    {
        if (_hasCollided) return;
        _hasCollided = true;

        // spawn impact once
        if (impactPrefab != null && collision.contacts.Length > 0)
        {
            var contact = collision.contacts[0];

            // instantiate the prefab’s GameObject
            GameObject fxObj = Instantiate(
                impactPrefab.gameObject,
                contact.point,
                Quaternion.LookRotation(contact.normal)
            );

            // disable looping on every ParticleSystem in it
            foreach (var ps in fxObj.GetComponentsInChildren<ParticleSystem>())
            {
                var main = ps.main;
                main.loop = false;
                ps.Play();
            }

            // figure out how long it really needs to live
            var rootMain = fxObj.GetComponent<ParticleSystem>().main;
            float maxLifetime = rootMain.startLifetime.constantMax;
            float totalLife = rootMain.duration + maxLifetime;

            Destroy(fxObj, totalLife);
        }

        // damage an enemy if we hit one
        if (collision.collider.CompareTag("Enemy"))
        {
            var hp = collision.collider.GetComponent<EnemyHealth>();
            if (hp != null) hp.TakeDamage(damage);
        }

        // kill the bullet so it can’t fire again
        Destroy(gameObject);
    }
}
