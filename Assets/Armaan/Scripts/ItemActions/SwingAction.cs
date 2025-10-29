using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class SwingAction : MonoBehaviour
{
    public float swingDuration = 0.2f;
    public float swingAngle = 90f;
    public int damage = 10;

    private EquipManager equipManager;
    private bool isSwinging = false;

    public AudioSource SwingAudio;

    void Start()
    {
        equipManager = GetComponent<EquipManager>();
    }

    void Update()
    {
        if (equipManager.equipped && Mouse.current.leftButton.wasPressedThisFrame && !isSwinging)
        {
            StartCoroutine(SwingSword());
        }
    }

    private IEnumerator SwingSword()
    {

        if (SwingAudio != null)
            SwingAudio.Play();

        isSwinging = true;

        Quaternion originalRotation = transform.localRotation;
        Quaternion forwardRotation = originalRotation * Quaternion.Euler(swingAngle, 0f, 0f);

        float elapsed = 0f;

        // forward swing
        while (elapsed < swingDuration)
        {
            float t = elapsed / swingDuration;
            transform.localRotation = Quaternion.Slerp(originalRotation, forwardRotation, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localRotation = forwardRotation;

        elapsed = 0f;

        // return swing
        while (elapsed < swingDuration)
        {
            float t = elapsed / swingDuration;
            transform.localRotation = Quaternion.Slerp(forwardRotation, originalRotation, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localRotation = originalRotation;

        isSwinging = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isSwinging) return;
        Debug.Log(other.name);

        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }
    }
}
