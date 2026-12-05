
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ExitDilemmaTrigger : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";
    private const float SOUND_MIN_DISTANCE = 3f;
    private const float SOUND_MAX_DISTANCE = 30f;

    [Header("References")]
    [SerializeField] private CageManager cageManager;
    [SerializeField] private GameHUDController hud;
    [SerializeField] private DogController dog;
    [SerializeField] private ThirdPersonCamera thirdPersonCamera;

    [Header("Points de la cinematic")]
    [SerializeField] private Transform exitCameraPosition;
    [SerializeField] private Transform exitLookTarget;
    [SerializeField] private Transform stairsCameraPosition;
    [SerializeField] private Transform stairsLookTarget;

    [Header("Son")]
    [SerializeField] private AudioClip whimperClip;
    [SerializeField, Range(0f, 1f)] private float whimperVolume = 1f;
    [SerializeField] private Transform soundSource;

    [Header("Mise en scene")]
    [SerializeField] private float delayBeforeDialogue = 4f;
    [SerializeField] private bool freezeDog = true;

    private bool triggered;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;

        if (cageManager == null)
            cageManager = FindFirstObjectByType<CageManager>();

        if (hud == null)
            hud = FindFirstObjectByType<GameHUDController>();

        if (dog == null)
            dog = FindFirstObjectByType<DogController>();

        if (thirdPersonCamera == null)
            thirdPersonCamera = FindFirstObjectByType<ThirdPersonCamera>();

        if (soundSource == null)
            soundSource = transform;
    }

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag(PLAYER_TAG)) return;
        if (cageManager == null || !cageManager.StartCageEscaped) return;

        // Tous les chiens sont deja libres : aucun dilemme
        if (cageManager.AllDogsFreed)
        {
            triggered = true;
            return;
        }

        // Au moins 1 chien deja libere avant la sortie : rappel court sans cinematique (Option A)
        if (cageManager.HasFreedAnyDog)
        {
            triggered = true;
            if (hud == null || !hud.IsDialogueOpen())
            {
                cageManager.ShowStillDogsLeftDialogue();
            }
            return;
        }

        if (cageManager.DilemmaDone) return;

        triggered = true;
        StartCoroutine(DilemmaSequence());
    }

    private IEnumerator DilemmaSequence()
    {
        // 1. Le chien entend d'abord les couinements
        PlayWhimper();

        // 2. Il continue à regarder autour de lui pendant un court instant
        yield return new WaitForSeconds(1.2f);

        // 3. Il comprend d'où vient le bruit et s'arrête
        if (freezeDog && dog != null)
        {
            dog.canMove = false;
        }

        // 4. La cinématique commence
        bool cinematicPointsAssigned =
            thirdPersonCamera != null &&
            exitCameraPosition != null &&
            exitLookTarget != null &&
            stairsCameraPosition != null &&
            stairsLookTarget != null;

        if (cinematicPointsAssigned)
        {
            yield return StartCoroutine(
                thirdPersonCamera.PlayDilemmaCinematic(
                    exitCameraPosition,
                    exitLookTarget,
                    stairsCameraPosition,
                    stairsLookTarget
                )
            );
        }
        else
        {
            Debug.LogWarning(
                "ExitDilemmaTrigger : points de cinematic manquants."
            );

            yield return new WaitForSeconds(delayBeforeDialogue);
        }

        // 5. Premier dialogue : hesitation
        cageManager.ShowHesitationDialogue();

        if (hud != null)
        {
            while (hud.IsDialogueOpen())
            {
                yield return null;
            }
        }

        // 6. Deuxieme dialogue : dilemme
        cageManager.OnExitDilemma();

        if (hud != null)
        {
            while (hud.IsDialogueOpen())
            {
                yield return null;
            }
        }

        // 7. Troisieme dialogue : determination
        cageManager.ShowRiskoussDialogue();

        if (hud != null)
        {
            while (hud.IsDialogueOpen())
            {
                yield return null;
            }
        }

        // 8. Le chien peut repartir
        if (freezeDog && dog != null)
        {
            dog.canMove = true;
        }
    }

    private void PlayWhimper()
    {
        if (whimperClip == null)
        {
            Debug.LogWarning(
                "ExitDilemmaTrigger : aucun son de couinement assigne."
            );
            return;
        }

        AudioSource source = soundSource.GetComponent<AudioSource>();

        if (source == null)
        {
            source = soundSource.gameObject.AddComponent<AudioSource>();
        }

        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = SOUND_MIN_DISTANCE;
        source.maxDistance = SOUND_MAX_DISTANCE;

        source.PlayOneShot(whimperClip, whimperVolume);
    }
}
