using UnityEngine;
using UnityEngine.UI;

public class ConsumeBarUI : MonoBehaviour
{
    public static ConsumeBarUI Instance;
    public GameObject barObject;
    public Slider barSlider;

    private void Awake()
    {
        Instance = this;
        barObject.SetActive(false);
    }

    public void StartConsume(float duration)
    {
        barObject.SetActive(true);
        StartCoroutine(ConsumeRoutine(duration));
    }

    private System.Collections.IEnumerator ConsumeRoutine(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            barSlider.value = elapsed / duration;
            yield return null;
        }
        barObject.SetActive(false);
    }

    public void CancelConsume()
    {
        if (barObject != null)
        {
            StopAllCoroutines();
            barObject.SetActive(false);
        }
    }
}
