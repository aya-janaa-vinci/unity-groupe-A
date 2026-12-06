using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class SplashScreenController : MonoBehaviour
{
    private const string NEXT_SCENE = "menu_scene";
    private const float LOGO_DURATION = 4.2f;
    private const float LOGO_FADE_OUT = 0.45f;
    private const float PAUSE_BETWEEN_PHASES = 0.15f;
    private const float DISCLAIMER_FADE_IN = 0.7f;
    private const float DISCLAIMER_FADE_OUT = 0.6f;
    private const float DISCLAIMER_INPUT_LOCK = 0.35f;
    private const float HINT_PULSE_SPEED = 2.4f;
    private const float SKIP_LOCK_DURATION = 0.4f;
    private const float MAX_FRAME_DELTA = 0.05f;
    private const float UI_SCALE = 0.65f;

    private enum SplashPhase
    {
        Warmup,
        Logo,
        Gap,
        Disclaimer,
        Done
    }

    [SerializeField] private AudioSource splashAudioSource;
    [SerializeField] private AudioClip splashSound;
    [SerializeField] private AudioClip disclaimerSound;
    [SerializeField] [Range(0f, 1f)] private float disclaimerVolume = 0.78f;
    [SerializeField] private bool allowSkip = true;

    private VisualElement logoStage;
    private VisualElement disclaimerStage;
    private VisualElement layerM;
    private VisualElement layerW;
    private VisualElement layerA;
    private VisualElement layerR;
    private VisualElement layerGames;
    private Label disclaimerSkipHint;

    private SplashPhase phase = SplashPhase.Warmup;
    private float phaseElapsed;
    private float totalElapsed;
    private int warmupFrames;
    private float initialVolume = 0.85f;
    private bool disclaimerExiting;
    private float disclaimerExitElapsed;

    private void OnEnable()
    {
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = false;

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        logoStage = root.Q<VisualElement>("LogoStage");
        disclaimerStage = root.Q<VisualElement>("DisclaimerStage");
        layerM = root.Q<VisualElement>("LayerM");
        layerW = root.Q<VisualElement>("LayerW");
        layerA = root.Q<VisualElement>("LayerA");
        layerR = root.Q<VisualElement>("LayerR");
        layerGames = root.Q<VisualElement>("LayerGames");
        disclaimerSkipHint = root.Q<Label>("DisclaimerSkipHint");

        phase = SplashPhase.Warmup;
        phaseElapsed = 0f;
        totalElapsed = 0f;
        warmupFrames = 0;
        disclaimerExiting = false;
        disclaimerExitElapsed = 0f;

        if (logoStage != null)
        {
            logoStage.style.display = DisplayStyle.Flex;
            logoStage.style.opacity = 1f;
        }
        if (disclaimerStage != null)
        {
            disclaimerStage.style.display = DisplayStyle.None;
            disclaimerStage.style.opacity = 0f;
        }

        ApplyTimeline(0f);
    }

    private void Update()
    {
        if (phase == SplashPhase.Done) return;

        // Attend 2 frames que l'initialisation de la scene / Play Mode soit terminee
        // afin que le son et l'animation demarrent exactement ensemble
        if (phase == SplashPhase.Warmup)
        {
            warmupFrames++;
            if (warmupFrames < 2) return;

            phase = SplashPhase.Logo;
            phaseElapsed = 0f;
            if (splashAudioSource != null && splashSound != null)
            {
                initialVolume = splashAudioSource.volume;
                splashAudioSource.clip = splashSound;
                splashAudioSource.loop = false;
                splashAudioSource.Play();
            }
            return;
        }

        float dt = Mathf.Min(Time.unscaledDeltaTime, MAX_FRAME_DELTA);
        totalElapsed += dt;

        if (phase == SplashPhase.Disclaimer)
        {
            if (!disclaimerExiting && phaseElapsed >= DISCLAIMER_INPUT_LOCK && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
            {
                disclaimerExiting = true;
                disclaimerExitElapsed = 0f;
            }
        }
        else if (allowSkip && totalElapsed >= SKIP_LOCK_DURATION && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
        {
            LoadNextScene();
            return;
        }

        if (phase == SplashPhase.Logo)
        {
            UpdateLogoPhase(dt);
        }
        else if (phase == SplashPhase.Gap)
        {
            phaseElapsed += dt;
            if (phaseElapsed >= PAUSE_BETWEEN_PHASES)
            {
                StartDisclaimerPhase();
            }
        }
        else if (phase == SplashPhase.Disclaimer)
        {
            UpdateDisclaimerPhase(dt);
        }
    }

    private void UpdateLogoPhase(float dt)
    {
        // Synchronise l'animation directement sur l'horloge audio (zero decalage)
        if (splashAudioSource != null && splashAudioSource.isPlaying)
        {
            phaseElapsed = Mathf.Max(phaseElapsed, splashAudioSource.time);
        }
        else
        {
            phaseElapsed += dt;
        }

        ApplyTimeline(Mathf.Clamp01(phaseElapsed / LOGO_DURATION));

        if (phaseElapsed >= LOGO_DURATION)
        {
            float fadeOut = Mathf.Clamp01((phaseElapsed - LOGO_DURATION) / LOGO_FADE_OUT);
            if (logoStage != null)
            {
                logoStage.style.opacity = 1f - fadeOut;
            }
            if (splashAudioSource != null && splashAudioSource.isPlaying)
            {
                splashAudioSource.volume = initialVolume * (1f - fadeOut);
            }
            if (fadeOut >= 1f)
            {
                if (logoStage != null) logoStage.style.display = DisplayStyle.None;
                if (splashAudioSource != null && splashAudioSource.isPlaying) splashAudioSource.Stop();
                phase = SplashPhase.Gap;
                phaseElapsed = 0f;
            }
        }
    }

    private void StartDisclaimerPhase()
    {
        phase = SplashPhase.Disclaimer;
        phaseElapsed = 0f;
        disclaimerExiting = false;
        disclaimerExitElapsed = 0f;

        if (disclaimerStage != null)
        {
            disclaimerStage.style.display = DisplayStyle.Flex;
            disclaimerStage.style.opacity = 0f;
        }

        if (splashAudioSource != null && disclaimerSound != null)
        {
            splashAudioSource.volume = disclaimerVolume;
            splashAudioSource.clip = disclaimerSound;
            splashAudioSource.loop = false;
            splashAudioSource.Play();
        }
    }

    private void UpdateDisclaimerPhase(float dt)
    {
        phaseElapsed += dt;

        float opacity;
        if (disclaimerExiting)
        {
            disclaimerExitElapsed += dt;
            float fadeOut = Mathf.Clamp01(disclaimerExitElapsed / DISCLAIMER_FADE_OUT);
            opacity = 1f - fadeOut;

            if (splashAudioSource != null && splashAudioSource.isPlaying)
            {
                splashAudioSource.volume = disclaimerVolume * opacity;
            }

            if (disclaimerStage != null)
            {
                disclaimerStage.style.opacity = opacity;
            }
            if (disclaimerSkipHint != null)
            {
                disclaimerSkipHint.style.opacity = 0f;
            }

            if (fadeOut >= 1f)
            {
                LoadNextScene();
            }
            return;
        }

        opacity = Mathf.Clamp01(phaseElapsed / DISCLAIMER_FADE_IN);
        if (disclaimerStage != null)
        {
            disclaimerStage.style.opacity = opacity;
        }

        if (disclaimerSkipHint != null)
        {
            if (phaseElapsed >= DISCLAIMER_FADE_IN)
            {
                float pulse = 0.35f + 0.45f * (0.5f + 0.5f * Mathf.Sin((phaseElapsed - DISCLAIMER_FADE_IN) * HINT_PULSE_SPEED));
                disclaimerSkipHint.style.opacity = pulse;
            }
            else
            {
                disclaimerSkipHint.style.opacity = 0f;
            }
        }
    }

    private void ApplyTimeline(float tNorm)
    {
        // 1. M — glissement vers la droite (15.476% -> 41.667%)
        if (layerM != null)
        {
            float e = EvalSegmentEaseOut(tNorm, 0.15476f, 0.41667f);
            float dx = Mathf.LerpUnclamped(-276.308f * UI_SCALE, 0f, e);
            float dy = Mathf.LerpUnclamped(-61.5f * UI_SCALE, 0f, e);
            layerM.style.translate = new Translate(new Length(dx, LengthUnit.Pixel), new Length(dy, LengthUnit.Pixel));
        }

        // 2. W — glissement vers la gauche (15.476% -> 41.667%)
        if (layerW != null)
        {
            float e = EvalSegmentEaseOut(tNorm, 0.15476f, 0.41667f);
            float dx = Mathf.LerpUnclamped(276.32f * UI_SCALE, 0f, e);
            float dy = Mathf.LerpUnclamped(61.5f * UI_SCALE, 0f, e);
            layerW.style.translate = new Translate(new Length(dx, LengthUnit.Pixel), new Length(dy, LengthUnit.Pixel));
        }

        // 3. A — apparition angulaire
        if (layerA != null)
        {
            float eOp = EvalSegmentEaseOut(tNorm, 0.30952f, 0.44048f);
            float eTr = EvalSegmentEaseOut(tNorm, 0.30952f, 0.46429f);
            layerA.style.opacity = eOp;
            float dx = Mathf.LerpUnclamped(22f * UI_SCALE, 0f, eTr);
            layerA.style.translate = new Translate(new Length(dx, LengthUnit.Pixel), new Length(0f, LengthUnit.Pixel));
        }

        // 4. R — apparition angulaire
        if (layerR != null)
        {
            float eOp = EvalSegmentEaseOut(tNorm, 0.33810f, 0.46905f);
            float eTr = EvalSegmentEaseOut(tNorm, 0.33810f, 0.49286f);
            layerR.style.opacity = eOp;
            float dx = Mathf.LerpUnclamped(-22f * UI_SCALE, 0f, eTr);
            layerR.style.translate = new Translate(new Length(dx, LengthUnit.Pixel), new Length(0f, LengthUnit.Pixel));
        }

        // 5. GAMES — apparition finale sous WARM
        if (layerGames != null)
        {
            float eOp = EvalSegmentEaseOut(tNorm, 0.50000f, 0.65476f);
            float eTr = EvalSegmentEaseOut(tNorm, 0.50000f, 0.67857f);
            layerGames.style.opacity = eOp;
            float dy = Mathf.LerpUnclamped(12f * UI_SCALE, 0f, eTr);
            layerGames.style.translate = new Translate(new Length(0f, LengthUnit.Pixel), new Length(dy, LengthUnit.Pixel));
        }
    }

    private void LoadNextScene()
    {
        phase = SplashPhase.Done;
        if (splashAudioSource != null && splashAudioSource.isPlaying)
        {
            splashAudioSource.Stop();
        }
        UnityEngine.Cursor.visible = true;
        SceneManager.LoadScene(NEXT_SCENE);
    }

    // Courbe cubic-bezier(0.22, 1, 0.36, 1) (Expo Ease-Out Figma)
    private static float EvalSegmentEaseOut(float t, float start, float end)
    {
        if (t <= start) return 0f;
        if (t >= end) return 1f;
        float x = (t - start) / (end - start);
        return CubicBezier(x, 0.22f, 1f, 0.36f, 1f);
    }

    private static float CubicBezier(float x, float x1, float y1, float x2, float y2)
    {
        float u = x;
        for (int i = 0; i < 6; i++)
        {
            float bx = SampleBezier(u, x1, x2) - x;
            float dx = SampleBezierDerivative(u, x1, x2);
            if (Mathf.Abs(dx) < 1e-5f) break;
            u = Mathf.Clamp01(u - bx / dx);
        }
        return SampleBezier(u, y1, y2);
    }

    private static float SampleBezier(float u, float p1, float p2)
    {
        float inv = 1f - u;
        return 3f * inv * inv * u * p1 + 3f * inv * u * u * p2 + u * u * u;
    }

    private static float SampleBezierDerivative(float u, float p1, float p2)
    {
        float inv = 1f - u;
        return 3f * inv * inv * p1 + 6f * inv * u * (p2 - p1) + 3f * u * u * (1f - p2);
    }
}
