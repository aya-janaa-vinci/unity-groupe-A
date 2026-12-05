using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>
/// Gere des transitions fluides style "Zoom dans le Noir" (fondu noir plein ecran +
/// leger zoom avant + baisse progressive de la musique + son de transition optionnel).
/// S'auto-cree a la demande en DontDestroyOnLoad (aucun prefab ni package uGUI requis).
///
/// Utilisation depuis n'importe quel script :
///     SceneTransitionFader.LoadScene("main_game");
///     SceneTransitionFader.LoadScene("main_game", playClickSound, root);
/// </summary>
public class SceneTransitionFader : MonoBehaviour
{
    private const float FADE_OUT_DURATION = 0.95f;
    private const float DARK_HOLD_DURATION = 0.15f;
    private const float FADE_IN_DURATION = 0.65f;
    private const float MAX_UI_ZOOM = 1.08f;
    private const float CAMERA_FOV_ZOOM_FACTOR = 0.90f;

    private static SceneTransitionFader instance;

    private AudioSource sfxSource;
    private Texture2D blackTexture;
    private float overlayAlpha = 0f;
    private bool isTransitioning = false;

    public static void LoadScene(
        string sceneName,
        AudioClip transitionClip = null,
        VisualElement uiZoomTarget = null,
        float clipVolume = 0.85f)
    {
        EnsureInstance();
        instance.StartTransition(sceneName, transitionClip, uiZoomTarget, clipVolume);
    }

    private static void EnsureInstance()
    {
        if (instance != null) return;

        GameObject rootGo = new GameObject("SceneTransitionFader");

        AudioSource audio = rootGo.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.spatialBlend = 0f; // 2D stereo

        instance = rootGo.AddComponent<SceneTransitionFader>();
        instance.sfxSource = audio;
        instance.CreateBlackTexture();

        DontDestroyOnLoad(rootGo);
    }

    private void CreateBlackTexture()
    {
        blackTexture = new Texture2D(1, 1);
        blackTexture.SetPixel(0, 0, new Color(0.02f, 0.028f, 0.04f, 1f));
        blackTexture.Apply();
    }

    private void OnGUI()
    {
        if (overlayAlpha <= 0.001f || blackTexture == null) return;

        GUI.depth = -10000;
        Color prev = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, overlayAlpha);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), blackTexture);
        GUI.color = prev;
    }

    private void StartTransition(string sceneName, AudioClip transitionClip, VisualElement uiZoomTarget, float clipVolume)
    {
        if (isTransitioning) return;
        StartCoroutine(TransitionCoroutine(sceneName, transitionClip, uiZoomTarget, clipVolume));
    }

    private IEnumerator TransitionCoroutine(string sceneName, AudioClip transitionClip, VisualElement uiZoomTarget, float clipVolume)
    {
        isTransitioning = true;

        // Joue le son de transition (survit au changement de scene grace a DontDestroyOnLoad)
        if (transitionClip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(transitionClip, clipVolume);
        }

        // Prepare le zoom et un voile noir dans l'UI active (garantit le rendu au-dessus de UI Toolkit)
        VisualElement uiFadeVeil = null;
        if (uiZoomTarget != null)
        {
            uiZoomTarget.style.transformOrigin = new TransformOrigin(
                new Length(50f, LengthUnit.Percent),
                new Length(50f, LengthUnit.Percent));

            uiFadeVeil = new VisualElement();
            uiFadeVeil.style.position = Position.Absolute;
            uiFadeVeil.style.left = 0;
            uiFadeVeil.style.top = 0;
            uiFadeVeil.style.right = 0;
            uiFadeVeil.style.bottom = 0;
            uiFadeVeil.style.backgroundColor = new Color(0.02f, 0.028f, 0.04f, 1f);
            uiFadeVeil.style.opacity = 0f;
            uiFadeVeil.pickingMode = PickingMode.Position; // Bloque les doubles clics
            uiZoomTarget.Add(uiFadeVeil);
        }

        Camera cam = uiZoomTarget == null ? Camera.main : null;
        float startFov = cam != null ? cam.fieldOfView : 60f;

        // Recupere les AudioSources actifs (ex: musique du menu) pour les baisser en douceur
        AudioSource[] activeSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        List<AudioSource> sourcesToFade = new List<AudioSource>();
        List<float> startVolumes = new List<float>();

        foreach (AudioSource src in activeSources)
        {
            if (src != null && src != sfxSource && src.isPlaying)
            {
                sourcesToFade.Add(src);
                startVolumes.Add(src.volume);
            }
        }

        // 1. Zoom doux + fondu vers le noir + baisse progressive de la musique
        float t = 0f;
        while (t < FADE_OUT_DURATION)
        {
            t += Time.unscaledDeltaTime;
            float linear = Mathf.Clamp01(t / FADE_OUT_DURATION);
            float eased = EaseInOut(linear);

            overlayAlpha = eased;
            if (uiFadeVeil != null) uiFadeVeil.style.opacity = eased;

            if (uiZoomTarget != null)
            {
                float sc = Mathf.Lerp(1f, MAX_UI_ZOOM, eased);
                uiZoomTarget.style.scale = new Scale(new Vector3(sc, sc, 1f));
            }
            else if (cam != null)
            {
                cam.fieldOfView = Mathf.Lerp(startFov, startFov * CAMERA_FOV_ZOOM_FACTOR, eased);
            }

            for (int i = 0; i < sourcesToFade.Count; i++)
            {
                if (sourcesToFade[i] != null)
                {
                    sourcesToFade[i].volume = startVolumes[i] * (1f - linear);
                }
            }

            yield return null;
        }

        overlayAlpha = 1f;
        if (uiFadeVeil != null) uiFadeVeil.style.opacity = 1f;

        // 2. Chargement de la nouvelle scene
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);

        // Courte respiration dans le noir pendant que la nouvelle scene s'initialise
        float hold = 0f;
        while (hold < DARK_HOLD_DURATION)
        {
            hold += Time.unscaledDeltaTime;
            yield return null;
        }

        // 3. Fondu depuis le noir vers la nouvelle scene
        t = 0f;
        while (t < FADE_IN_DURATION)
        {
            t += Time.unscaledDeltaTime;
            float eased = EaseInOut(Mathf.Clamp01(t / FADE_IN_DURATION));
            overlayAlpha = 1f - eased;
            yield return null;
        }

        overlayAlpha = 0f;
        isTransitioning = false;
    }

    private static float EaseInOut(float t)
    {
        return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) * 0.5f;
    }
}

