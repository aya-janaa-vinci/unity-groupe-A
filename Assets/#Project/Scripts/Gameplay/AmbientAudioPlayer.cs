using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientAudioPlayer : MonoBehaviour
{
    private const float DISTANT_WALL_CUTOFF = 1100f;

    [SerializeField] private List<AudioClip> clips = new List<AudioClip>();
    [SerializeField] private float minStartDelay = 0f;
    [SerializeField] private float maxStartDelay = 0f;
    [SerializeField] private float minInterval = 0f;
    [SerializeField] private float maxInterval = 0f;
    [SerializeField] private float minPitch = 1f;
    [SerializeField] private float maxPitch = 1f;
    [SerializeField] private bool applyDistantWallEffect = false;

    private AudioSource audioSource;
    private float waitTimer = 0f;
    private int lastIndex = -1;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;

        if (applyDistantWallEffect)
        {
            AudioLowPassFilter lowPass = gameObject.AddComponent<AudioLowPassFilter>();
            lowPass.cutoffFrequency = DISTANT_WALL_CUTOFF;

            AudioReverbFilter reverb = gameObject.AddComponent<AudioReverbFilter>();
            reverb.reverbPreset = AudioReverbPreset.StoneCorridor;
        }
    }

    private void Start()
    {
        waitTimer = Random.Range(minStartDelay, maxStartDelay);

        if (waitTimer <= 0f)
        {
            PlayRandomClip();
        }
    }

    private void Update()
    {
        if (clips == null || clips.Count == 0 || audioSource.isPlaying) return;

        waitTimer -= Time.deltaTime;
        if (waitTimer <= 0f)
        {
            PlayRandomClip();
        }
    }

    private void PlayRandomClip()
    {
        if (clips == null || clips.Count == 0) return;

        int chosenIndex = Random.Range(0, clips.Count);
        if (clips.Count > 1 && chosenIndex == lastIndex)
        {
            chosenIndex = (chosenIndex + 1) % clips.Count;
        }

        lastIndex = chosenIndex;
        AudioClip clip = clips[chosenIndex];
        if (clip == null) return;

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.clip = clip;
        audioSource.Play();

        waitTimer = Random.Range(minInterval, maxInterval);
    }
}
