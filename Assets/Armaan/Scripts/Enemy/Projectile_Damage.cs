using UnityEngine;

public class Projectile_Damage : MonoBehaviour
{
    [Tooltip("How much damage this projectile does on hit")]
    public int damage = 10;
    
    [Tooltip("Seconds before the projectile self‑destructs if it never hits anything")]
    public float lifetime = 5f;

    private void Start()
    {
        // make sure it cleans itself up
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // if you used a trigger collider instead, rename this to OnTriggerEnter(Collider other)
        var ph = collision.collider.GetComponent<PlayerHealth>();
        if (ph != null)
        {
            ph.TakeDamage(damage);
        }
        // either way, destroy the projectile on first contact
        Destroy(gameObject);
    }
}
