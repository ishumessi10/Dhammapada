using UnityEngine;

public class BlinkStaminaIcon : MonoBehaviour
{
    public StaminaManager staminaManager;
    private CanvasGroup iconCanvasGroup;

    public float fadeDuration = 0.5f;
    public float visibleAlpha = 1f;
    public float hiddenAlpha = 0.2f;
    public float blinkSpeed = 0.1f; 

    private float previousStamina;
    private bool isBlinking = false;
    private Coroutine blinkCoroutine;

    void Start()
    {
        iconCanvasGroup = GetComponent<CanvasGroup>();
        previousStamina = staminaManager.currentStamina;
        iconCanvasGroup.alpha = visibleAlpha;
    }

    void Update()
    {
        float currentStamina = staminaManager.currentStamina;

        if (currentStamina < previousStamina) 
        {
            if (!isBlinking)
            {
                isBlinking = true;
                if (blinkCoroutine != null)
                    StopCoroutine(blinkCoroutine);
                blinkCoroutine = StartCoroutine(BlinkIcon());
            }
        }
        else if (currentStamina >= previousStamina)
        {
            if (isBlinking)
            {
                isBlinking = false;
                if (blinkCoroutine != null)
                    StopCoroutine(blinkCoroutine);
                StartCoroutine(FadeTo(visibleAlpha)); 
            }
        }

        previousStamina = currentStamina;
    }

    System.Collections.IEnumerator BlinkIcon()
    {
        while (isBlinking)
        {
            yield return StartCoroutine(FadeTo(visibleAlpha));
            yield return new WaitForSeconds(blinkSpeed);
            yield return StartCoroutine(FadeTo(hiddenAlpha));
            yield return new WaitForSeconds(blinkSpeed);
        }
    }

    System.Collections.IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = iconCanvasGroup.alpha;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            iconCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }

        iconCanvasGroup.alpha = targetAlpha;
    }
}
