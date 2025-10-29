using System.Collections;
using UnityEngine;

public class StaminaBarVisibility : MonoBehaviour
{
    public StaminaManager staminaManager; 
    private CanvasGroup canvasGroup; 
    private float timeFull = 0f;
    private bool isStaminaFull = false; 
    private bool isFading = false;

    public float fadeDuration = 1f;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        if (staminaManager.currentStamina == staminaManager.maxStamina)
        {
            if (!isStaminaFull)
            {
                isStaminaFull = true;
                timeFull = Time.time;
            }

            if (Time.time - timeFull >= 3f && canvasGroup.alpha > 0f && !isFading)
            {
                StartCoroutine(FadeOut());
            }
        }
        else
        {
            isStaminaFull = false;
            if (canvasGroup.alpha < 1f && !isFading)
            {
                StartCoroutine(FadeIn()); 
            }
        }
    }

    private IEnumerator FadeOut()
    {
        isFading = true;
        float startAlpha = canvasGroup.alpha;
        float timeElapsed = 0f;

        while (timeElapsed < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, timeElapsed / fadeDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = 0f; 
        isFading = false;
    }

    private IEnumerator FadeIn()
    {
        isFading = true;
        float startAlpha = canvasGroup.alpha;
        float timeElapsed = 0f;

        while (timeElapsed < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 1f, timeElapsed / fadeDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = 1f;
        isFading = false;
    }
}
