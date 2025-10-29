using UnityEngine;

public class FloorMover : MonoBehaviour
{
    [Header("Endpoints (world X)")]
    public float minZ = 120f;
    public float maxZ = 140f;

    [Header("Movement")]
    public float speed = 5f;
    [Tooltip("If true, first move will be toward +X (maxX); if false, toward –X (minX)")]
    public bool startPositive = true;

    // internal state
    private bool movingPositive;

    void Start()
    {
        // decide initial position & direction
        movingPositive = startPositive;
        Vector3 p = transform.position;
        p.z = startPositive ? minZ : maxZ;
        transform.position = p;
    }

    void Update()
    {
        // pick current target
        float targetZ = movingPositive ? maxZ : minZ;

        // move toward it
        Vector3 p = transform.position;
        p.z = Mathf.MoveTowards(p.z, targetZ, speed * Time.deltaTime);
        transform.position = p;

        // if reached endpoint, flip direction
        if (Mathf.Approximately(p.z, targetZ))
            movingPositive = !movingPositive;
    }
}