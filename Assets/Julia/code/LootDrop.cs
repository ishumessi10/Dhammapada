using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LootDrop : MonoBehaviour
{
    private Vector3 velocity;
    private Rigidbody rb;
    private Vector3 startPosition;
    private bool floating = false;
    private float floatSpeed = 2f;
    private float floatHeight = 1f;
    private Vector3 floatOrigin;

    private float glowPulseSpeed = 2f;
    private Color glowColor = Color.yellow;

    private Renderer[] renderers;

    public bool startAnimation = false;
    private bool hasInitialized = false;

    void Update()
    {
        if (!startAnimation)
            return;

        if (!hasInitialized)
        {
            InitializeAnimation();
        }

        if (floating)
        {
            float emissionStrength = (Mathf.Sin(Time.time * glowPulseSpeed) + 1f) * 0.5f;
            foreach (Renderer rend in renderers)
            {
                foreach (Material mat in rend.materials)
                {
                    mat.SetColor("_EmissionColor", glowColor * emissionStrength);
                }
            }
        }

        rb.position += velocity * Time.deltaTime;

        Quaternion deltaRotation = Quaternion.Euler(new Vector3(Random.Range(-150f, 150f), Random.Range(150f, 250f), Random.Range(-150f, 150f)) * Time.deltaTime);
        rb.MoveRotation(rb.rotation * deltaRotation);

        velocity -= Vector3.up * 5 * Time.deltaTime;

        if (velocity.y <= 0f)
        {
            floating = true;
            floatOrigin = rb.position;
            velocity = Vector3.zero;
        }
    }

    private void InitializeAnimation()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer rend in renderers)
        {
            foreach (Material mat in rend.materials)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", glowColor);
            }
        }

        startPosition = transform.position;
        velocity = Vector3.up * Random.Range(4f, 6f);
        velocity += new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));

        hasInitialized = true;
    }
}
