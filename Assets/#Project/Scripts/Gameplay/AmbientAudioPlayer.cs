using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientAudioPlayer : MonoBehaviour
{
    private const float DISTANT_WALL_CUTOFF = 1100f;
    private const float FLOOR_BLEND_SPEED = 1.2f;

    [SerializeField] private List<AudioClip> clips = new List<AudioClip>();
    [SerializeField] private float minStartDelay = 0f;
    [SerializeField] private float maxStartDelay = 0f;
    [SerializeField] private float minInterval = 0f;
    [SerializeField] private float maxInterval = 0f;
    [SerializeField] private float minPitch = 1f;
    [SerializeField] private float maxPitch = 1f;
    [SerializeField] private bool applyDistantWallEffect = false;

    [Header("Transitions & Immersion")]
    [SerializeField] private float fadeDuration = 0f;
    [SerializeField] private bool crossfadeSeamless = false;
    [SerializeField] [Range(0f, 0.95f)] private float randomStereoPan = 0f;

    [Header("Escalade 2e etage (Chimere)")]
    [SerializeField] private float secondFloorHeightY = 4.5f;
    [SerializeField] private float secondFloorVolumeBoost = 1f;

    private AudioSource primarySource;
    private AudioSource secondarySource;
    private AudioSource activeSource;
    private AudioSource fadingOutSource;

    private float baseVolume = 1f;
    private float activeFadeEnvelope = 1f;
    private float fadingOutEnvelope = 0f;
    private float floorMultiplier = 1f;
    private float waitTimer = 0f;
    private int lastIndex = -1;
    private bool hasStartedFirstClip = false;
    private Transform playerTransform;

    private void Awake()
    {
        primarySource = GetComponent<AudioSource>();
        baseVolume = primarySource.volume;
        primarySource.playOnAwake = false;
        primarySource.loop = false;
        activeSource = primarySource;

        if (applyDistantWallEffect)
        {
            AudioLowPassFilter lowPass = gameObject.AddComponent<AudioLowPassFilter>();
            lowPass.cutoffFrequency = DISTANT_WALL_CUTOFF;

            AudioReverbFilter reverb = gameObject.AddComponent<AudioReverbFilter>();
            reverb.reverbPreset = AudioReverbPreset.StoneCorridor;
        }

        if (crossfadeSeamless)
        {
            secondarySource = gameObject.AddComponent<AudioSource>();
            CopyAudioSourceSettings(primarySource, secondarySource);
            secondarySource.playOnAwake = false;
            secondarySource.loop = false;
            secondarySource.volume = 0f;
        }
    }

    private void Start()
    {
        var dog = FindAnyObjectByType<DogController>();
        if (dog != null) playerTransform = dog.transform;

        waitTimer = Random.Range(minStartDelay, maxStartDelay);

        if (waitTimer <= 0f)
        {
            PlayNextClip(initialStart: true);
        }
    }

    private void Update()
    {
        if (clips == null || clips.Count == 0) return;

        UpdateFloorMultiplier();

        if (crossfadeSeamless)
        {
            UpdateSeamlessCrossfade();
            return;
        }

        if (activeSource.isPlaying)
        {
            UpdateSingleSourceFade();
            return;
        }

        waitTimer -= Time.deltaTime;
        if (waitTimer <= 0f)
        {
            PlayNextClip(initialStart: !hasStartedFirstClip);
        }
    }

    private void UpdateFloorMultiplier()
    {
        if (Mathf.Approximately(secondFloorVolumeBoost, 1f))
        {
            floorMultiplier = 1f;
            return;
        }

        float refY = 0f;
        if (playerTransform != null)
        {
            refY = playerTransform.position.y;
        }
        else if (Camera.main != null)
        {
            refY = Camera.main.transform.position.y;
        }

        float target = refY >= secondFloorHeightY ? secondFloorVolumeBoost : 1f;
        floorMultiplier = Mathf.MoveTowards(floorMultiplier, target, FLOOR_BLEND_SPEED * Time.deltaTime);
    }

    private void UpdateSeamlessCrossfade()
    {
        float fade = Mathf.Max(0.25f, fadeDuration);

        // Monte la piste active jusqu'a 1
        if (activeFadeEnvelope < 1f)
        {
            activeFadeEnvelope = Mathf.MoveTowards(activeFadeEnvelope, 1f, Time.deltaTime / fade);
        }

        // Descend l'ancienne piste jusqu'a 0 puis la coupe
        if (fadingOutSource != null)
        {
            fadingOutEnvelope = Mathf.MoveTowards(fadingOutEnvelope, 0f, Time.deltaTime / fade);
            fadingOutSource.volume = baseVolume * floorMultiplier * fadingOutEnvelope;
            if (fadingOutEnvelope <= 0.001f)
            {
                fadingOutSource.Stop();
                fadingOutSource = null;
            }
        }

        if (activeSource.isPlaying && activeSource.clip != null)
        {
            activeSource.volume = baseVolume * floorMultiplier * activeFadeEnvelope;
            float remaining = activeSource.clip.length - activeSource.time;
            float triggerWindow = Mathf.Min(fade, activeSource.clip.length * 0.45f);
            if (remaining <= triggerWindow)
            {
                // Bascule en fondu enchaine vers l'autre AudioSource
                fadingOutSource = activeSource;
                fadingOutEnvelope = activeFadeEnvelope;
                activeSource = (activeSource == primarySource) ? secondarySource : primarySource;
                PlayNextClip(initialStart: false);
            }
        }
        else
        {
            PlayNextClip(initialStart: !hasStartedFirstClip);
        }
    }

    private void UpdateSingleSourceFade()
    {
        if (fadeDuration <= 0.01f || activeSource.clip == null)
        {
            activeSource.volume = baseVolume * floorMultiplier;
            return;
        }

        float clipLen = activeSource.clip.length;
        float effFade = Mathf.Min(fadeDuration, clipLen * 0.4f);
        float t = activeSource.time;
        float rem = clipLen - t;

        float env = 1f;
        if (t < effFade)
        {
            env = Mathf.Clamp01(t / effFade);
        }
        else if (rem < effFade)
        {
            env = Mathf.Clamp01(rem / effFade);
        }

        activeSource.volume = baseVolume * floorMultiplier * env;
    }

    private void PlayNextClip(bool initialStart)
    {
        AudioClip clip = PickNextClip();
        if (clip == null) return;

        hasStartedFirstClip = true;
        activeSource.pitch = Random.Range(minPitch, maxPitch);

        if (randomStereoPan > 0.01f)
        {
            // Biaise vers gauche ou droite (evite le centre plat pour un vrai effet parano)
            float sign = Random.value < 0.5f ? -1f : 1f;
            activeSource.panStereo = sign * Random.Range(randomStereoPan * 0.35f, randomStereoPan);
        }
        else
        {
            activeSource.panStereo = 0f;
        }

        activeSource.clip = clip;

        if (crossfadeSeamless)
        {
            activeFadeEnvelope = initialStart ? 0.15f : 0f;
            activeSource.volume = baseVolume * floorMultiplier * activeFadeEnvelope;
        }
        else if (fadeDuration > 0.01f)
        {
            activeSource.volume = 0f;
        }
        else
        {
            activeSource.volume = baseVolume * floorMultiplier;
        }

        activeSource.Play();
        waitTimer = Random.Range(minInterval, maxInterval);
    }

    private AudioClip PickNextClip()
    {
        if (clips == null || clips.Count == 0) return null;

        int chosenIndex = Random.Range(0, clips.Count);
        if (clips.Count > 1 && chosenIndex == lastIndex)
        {
            chosenIndex = (chosenIndex + 1) % clips.Count;
        }

        lastIndex = chosenIndex;
        return clips[chosenIndex];
    }

    private static void CopyAudioSourceSettings(AudioSource src, AudioSource dst)
    {
        dst.outputAudioMixerGroup = src.outputAudioMixerGroup;
        dst.mute = src.mute;
        dst.bypassEffects = src.bypassEffects;
        dst.bypassListenerEffects = src.bypassListenerEffects;
        dst.bypassReverbZones = src.bypassReverbZones;
        dst.priority = src.priority;
        dst.spatialBlend = src.spatialBlend;
        dst.dopplerLevel = src.dopplerLevel;
        dst.minDistance = src.minDistance;
        dst.maxDistance = src.maxDistance;
        dst.rolloffMode = src.rolloffMode;
    }
}
