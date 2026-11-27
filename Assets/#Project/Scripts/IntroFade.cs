using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class IntroFade : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 15f;

    private PanelRenderer panelRenderer;
    private Coroutine fadeRoutine;
    private int uiVersion = -1;

    private void OnEnable()
    {
        panelRenderer = GetComponent<PanelRenderer>();

        if (panelRenderer == null)
        {
            Debug.LogError("IntroFade doit être placé sur l’objet qui possède le Panel Renderer.", this);
            return;
        }

        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDisable()
    {
        if (panelRenderer != null)
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        uiVersion = -1;
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (version == uiVersion)
            return;

        uiVersion = version;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeFromBlack(root));
    }

    private IEnumerator FadeFromBlack(VisualElement root)
    {
        root.style.opacity = 1f;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            root.style.opacity = 1f - elapsed / fadeDuration;
            elapsed += Time.deltaTime;
            yield return null;
        }

        root.style.opacity = 0f;
        fadeRoutine = null;
    }
}