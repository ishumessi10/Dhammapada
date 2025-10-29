using UnityEngine;
using System.Collections;

public class Activation : MonoBehaviour
{
    [Tooltip("How far up to move (in world units)")]
    public float moveDistance = 2.5f;

    [Tooltip("How long it takes to move up or down (seconds)")]
    public float moveDuration = 1f;

    [Tooltip("How long to wait at top and bottom of the motion (seconds)")]
    public float pauseDuration = 0.5f;

    [Tooltip("Extra pause after finishing a full cycle before starting again (seconds)")]
    public float cyclePauseDuration = 1f;

    private Vector3 originalPosition;

    public AudioSource SpikeAudio;

    void Start()
    {
        originalPosition = transform.position;
        StartCoroutine(MoveLoop());
    }

    private IEnumerator MoveLoop()
    {
        Vector3 upPosition = originalPosition + Vector3.up * moveDistance;

        while (true)
        {
            if (SpikeAudio != null)
                SpikeAudio.Play();
            // move up
            yield return StartCoroutine(MoveOverTime(upPosition, moveDuration));
            // wait at the top
            yield return new WaitForSeconds(pauseDuration);

            // move down
            yield return StartCoroutine(MoveOverTime(originalPosition, moveDuration));
            // wait at the bottom
            yield return new WaitForSeconds(pauseDuration);

            // extra pause before next cycle
            yield return new WaitForSeconds(cyclePauseDuration);
        }
    }

    private IEnumerator MoveOverTime(Vector3 targetPos, float duration)
    {
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.position = targetPos;
    }
}
