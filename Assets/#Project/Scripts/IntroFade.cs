using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class IntroFade : MonoBehaviour
{
    private const float CLOSED_LID_PERCENT = 55f;
    private const float OPEN_LID_PERCENT = -12f; // Sort completement avec la frange douce hors ecran

    // Proportions des 5 phases de la sequence "1 clignement" (total = 6.5 s par defaut)
    private const float PHASE1_BLACK_END = 1.2f / 6.5f;
    private const float PHASE2_PEEK_END = 2.3f / 6.5f;
    private const float PHASE3_BLINK_END = 3.1f / 6.5f;
    private const float PHASE4_OPENING_END = 4.6f / 6.5f;

    [SerializeField] private float totalDuration = 6.5f;

    private PanelRenderer panelRenderer;
    private Coroutine fadeRoutine;
    private DogController playerDog;
    private int uiVersion = -1;

    private void OnEnable()
    {
        panelRenderer = GetComponent<PanelRenderer>();

        if (panelRenderer == null)
        {
            Debug.LogError("IntroFade doit être placé sur l'objet qui possède le Panel Renderer.", this);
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

        if (playerDog != null)
            playerDog.canMove = true;

        uiVersion = -1;
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (version == uiVersion)
            return;

        uiVersion = version;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(PlayWakeUpSequence(root));
    }

    private IEnumerator PlayWakeUpSequence(VisualElement root)
    {
        VisualElement darkVeil = root.Q<VisualElement>("DarkVeil");
        VisualElement topEyelid = root.Q<VisualElement>("TopEyelid");
        VisualElement bottomEyelid = root.Q<VisualElement>("BottomEyelid");

        playerDog = FindFirstObjectByType<DogController>();
        if (playerDog != null)
            playerDog.canMove = false;

        root.style.display = DisplayStyle.Flex;
        ApplyEyeState(darkVeil, topEyelid, bottomEyelid, 0f, 1f);

        float elapsed = 0f;
        while (elapsed < totalDuration)
        {
            float progress = elapsed / totalDuration;
            EvaluateWakeUp(progress, out float openness, out float veilOpacity);
            ApplyEyeState(darkVeil, topEyelid, bottomEyelid, openness, veilOpacity);

            elapsed += Time.deltaTime;
            yield return null;
        }

        ApplyEyeState(darkVeil, topEyelid, bottomEyelid, 1f, 0f);
        root.style.display = DisplayStyle.None;

        if (playerDog != null)
            playerDog.canMove = true;

        fadeRoutine = null;
    }

    private void EvaluateWakeUp(float progress, out float openness, out float veilOpacity)
    {
        if (progress < PHASE1_BLACK_END)
        {
            float t = Mathf.SmoothStep(0f, 1f, progress / PHASE1_BLACK_END);
            openness = 0f;
            veilOpacity = Mathf.Lerp(1.0f, 0.96f, t);
        }
        else if (progress < PHASE2_PEEK_END)
        {
            float t = Mathf.SmoothStep(0f, 1f, (progress - PHASE1_BLACK_END) / (PHASE2_PEEK_END - PHASE1_BLACK_END));
            openness = Mathf.Lerp(0f, 0.34f, t);
            veilOpacity = Mathf.Lerp(0.96f, 0.38f, t);
        }
        else if (progress < PHASE3_BLINK_END)
        {
            float t = Mathf.SmoothStep(0f, 1f, (progress - PHASE2_PEEK_END) / (PHASE3_BLINK_END - PHASE2_PEEK_END));
            openness = Mathf.Lerp(0.34f, 0.04f, t);
            veilOpacity = Mathf.Lerp(0.38f, 0.85f, t);
        }
        else if (progress < PHASE4_OPENING_END)
        {
            float t = Mathf.SmoothStep(0f, 1f, (progress - PHASE3_BLINK_END) / (PHASE4_OPENING_END - PHASE3_BLINK_END));
            openness = Mathf.Lerp(0.04f, 0.72f, t);
            veilOpacity = Mathf.Lerp(0.85f, 0.14f, t);
        }
        else
        {
            float t = Mathf.SmoothStep(0f, 1f, (progress - PHASE4_OPENING_END) / (1f - PHASE4_OPENING_END));
            openness = Mathf.Lerp(0.72f, 1.0f, t);
            veilOpacity = Mathf.Lerp(0.14f, 0.0f, t);
        }
    }

    private void ApplyEyeState(VisualElement darkVeil, VisualElement topEyelid, VisualElement bottomEyelid, float openness, float veilOpacity)
    {
        if (darkVeil != null)
            darkVeil.style.opacity = veilOpacity;

        float lidHeight = Mathf.Lerp(CLOSED_LID_PERCENT, OPEN_LID_PERCENT, openness);
        if (topEyelid != null)
            topEyelid.style.height = Length.Percent(lidHeight);
        if (bottomEyelid != null)
            bottomEyelid.style.height = Length.Percent(lidHeight);
    }
}
