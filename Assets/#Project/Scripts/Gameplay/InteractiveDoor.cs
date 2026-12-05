
using UnityEngine;

// Porte qui s'ouvre / se ferme avec la touche E quand le joueur est proche.
public class InteractiveDoor : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";
    private const KeyCode INTERACT_KEY = KeyCode.E;

    [Header("Porte")]
    [SerializeField] private Transform doorTransform;
    [SerializeField] private float openAngleY = 90f;
    [SerializeField] private float doorSpeed = 4f;
    [SerializeField] private bool startOpen = false;

    [Header("Condition de déverrouillage")]
    [SerializeField] private bool requiresAllDogsFreed = false;
    [SerializeField] private CageManager cageManager;

    [Header("Sons")]
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 1f;

    [SerializeField] private GameHUDController hud;

    private bool isOpen;
    private bool isPlayerNearby;
    private bool wasDialogueOpen;
    private float nextInteractTime;
    private AudioSource audioSource;

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    void Start()
    {
        if (hud == null)
            hud = FindFirstObjectByType<GameHUDController>();

        if (doorTransform == null)
            doorTransform = transform;

        closedRotation = doorTransform.localRotation;
        openedRotation = closedRotation * Quaternion.Euler(0f, openAngleY, 0f);

        isOpen = startOpen;

        if (isOpen)
            doorTransform.localRotation = openedRotation;

        SetupAudio();
    }

    private void SetupAudio()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 2f;
        audioSource.maxDistance = 15f;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // La porte continue de tourner vers sa position souhaitée.
        Quaternion target = isOpen ? openedRotation : closedRotation;

        doorTransform.localRotation = Quaternion.Slerp(
            doorTransform.localRotation,
            target,
            doorSpeed * Time.deltaTime
        );

        if (!isPlayerNearby) return;

        bool dialogueOpen = hud != null && hud.IsDialogueOpen();
        if (wasDialogueOpen && !dialogueOpen)
        {
            nextInteractTime = Time.time + 0.35f;
        }
        wasDialogueOpen = dialogueOpen;

        if (dialogueOpen)
        {
            if (hud != null) hud.HidePrompt();
            return;
        }

        // Certaines portes nécessitent que tous les chiens soient libérés.
        if (requiresAllDogsFreed &&
            (cageManager == null || !cageManager.AllDogsFreed))
        {
            if (hud != null)
            {
                hud.ShowPrompt(
                    GameTexts.KEY_INTERACT,
                    GameTexts.PROMPT_DOOR_LOCKED
                );

                if (Time.time >= nextInteractTime && Input.GetKeyDown(INTERACT_KEY))
                {
                    hud.HidePrompt();
                    hud.ShowDialogue(
                        GameTexts.SPEAKER_PLAYER,
                        GameTexts.DLG_DOOR_REQUIRES_DOGS
                    );
                }
            }

            return;
        }

        if (hud != null)
        {
            hud.ShowPrompt(
                GameTexts.KEY_INTERACT,
                isOpen ? GameTexts.PROMPT_CLOSE_DOOR : GameTexts.PROMPT_OPEN_DOOR
            );
        }

        if (Time.time >= nextInteractTime && Input.GetKeyDown(INTERACT_KEY))
        {
            isOpen = !isOpen;
            PlayDoorSound();

            if (hud != null)
                hud.HidePrompt();
        }
    }

    private void PlayDoorSound()
    {
        AudioClip clip = isOpen ? openSound : closeSound;

        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip, soundVolume);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PLAYER_TAG))
            isPlayerNearby = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(PLAYER_TAG))
        {
            isPlayerNearby = false;

            if (hud != null)
                hud.HidePrompt();
        }
    }
}
