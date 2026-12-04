using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class InitialLoadingPanel : UIPanel
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private CanvasGroup lightingOrbCanvasGroup;

    [SerializeField] private float lightingFadeInDuration = 0.65f;
    [SerializeField] private float lightingHoldDuration = 0.15f;
    [SerializeField] private float lightingFadeOutDuration = 0.65f;
    [SerializeField] private float lightingPauseDuration = 0.15f;

    private Coroutine lightingCoroutine;

    [SerializeField] private float fadeDuration = 0.8f;
    [SerializeField] private float displayDuration = 1.8f;

    [SerializeField, Range(0, 1)]
    private float minLightingAlpha = 0.2f;

    [SerializeField, Range(0, 1)]
    private float maxLightingAlpha = 1.0f;

    private bool isFadingOut = false;

    private void Start()
    {
        StartCoroutine(ShowThenFadeRoutine());

        StartLightingCoroutine();
    }

    public void FadeOutAndClose()
    {
        if (!isOpen || isFadingOut)
        {
            return;
        }
        isFadingOut = true;

        StopLightingCoroutine();

        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        while (canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha -= Time.unscaledDeltaTime / fadeDuration;
            yield return null;
        }
        Close();
    }

    private IEnumerator ShowThenFadeRoutine()
    {
        yield return new WaitForSecondsRealtime(displayDuration);
        FadeOutAndClose();
    }

    private void StartLightingCoroutine()
    {
        StopLightingCoroutine();

        if (lightingOrbCanvasGroup == null)
        {
            Debug.LogWarning("El apartadod de lightingOrbCanvasGroup no ha sido asignad.");
            return;
        }

        lightingOrbCanvasGroup.alpha = minLightingAlpha;

        lightingCoroutine = StartCoroutine(LightingRoutine());
    }

    private void StopLightingCoroutine()
    {
        if (lightingCoroutine != null)
        {
            StopCoroutine(lightingCoroutine);
            lightingCoroutine = null;
        }
    }

    private IEnumerator LightingRoutine()
    {
        while (!isFadingOut)
        {
            yield return FadeLightingTo(maxLightingAlpha, lightingFadeInDuration);

            yield return new WaitForSecondsRealtime(lightingHoldDuration);

            yield return FadeLightingTo(minLightingAlpha, lightingFadeOutDuration);

            yield return new WaitForSecondsRealtime(lightingPauseDuration);
        }
    }

    private IEnumerator FadeLightingTo(float targetAlpha, float duration)
    {
        float initialAlpha = lightingOrbCanvasGroup.alpha;
        float elapsedTime = 0f;

        if (duration <= 0f)
        {
            lightingOrbCanvasGroup.alpha = targetAlpha;
            yield break;
        }

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsedTime / duration);

            lightingOrbCanvasGroup.alpha = Mathf.Lerp(initialAlpha, targetAlpha, progress);

            yield return null;
        }

        lightingOrbCanvasGroup.alpha = targetAlpha;
    }

    protected override void OnOpened()
    {
        canvasGroup.alpha = 1f;
        isFadingOut = false;

        StartLightingCoroutine();
    }
}
