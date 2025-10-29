// DissolveOnHit.cs
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(Rigidbody))]
public class DissolveOnHit : MonoBehaviour
{
    // HandFire will assign this in Start()
    public static ParticleSystem impactPrefab;

    [Tooltip("Shader property name for dissolve amount")]
    public string dissolveProperty = "_Cutoff";

    [Tooltip("Seconds it takes to go from current dissolve to fully dissolved")]
    public float dissolveDuration = 1f;

    private Material _instancedMat;
    private bool _isDissolving;

    void Awake()
    {
        // keep the target from falling over
        var rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void Start()
    {
        // instance the material so each object fades independently
        _instancedMat = GetComponent<Renderer>().material;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (_isDissolving)
            return;

        if (collision.collider.CompareTag("Projectile"))
        {
            // 1) spawn impact VFX at the contact point
            if (impactPrefab != null && collision.contacts.Length > 0)
            {
                var contact = collision.contacts[0];
                var rot = Quaternion.LookRotation(contact.normal);
                var fx = Instantiate(impactPrefab, contact.point, rot);
                Destroy(fx.gameObject, fx.main.duration);
            }

            // 2) destroy the bullet immediately
            Destroy(collision.collider.gameObject);

            // 3) kick off your dissolve routine
            StartCoroutine(DissolveRoutine());
        }
    }

    private IEnumerator DissolveRoutine()
    {
        _isDissolving = true;
        float startVal = _instancedMat.GetFloat(dissolveProperty);
        float elapsed = 0f;

        while (elapsed < dissolveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dissolveDuration);
            _instancedMat.SetFloat(dissolveProperty, Mathf.Lerp(startVal, 1f, t));
            yield return null;
        }

        // ensure full dissolve, then remove the object
        _instancedMat.SetFloat(dissolveProperty, 1f);
        Destroy(gameObject);
    }
}
