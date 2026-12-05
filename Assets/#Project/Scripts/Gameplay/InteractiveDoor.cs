
using UnityEngine;

public class InteractiveDoor : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";
    private const KeyCode INTERACT_KEY = KeyCode.E;
    private const string INTERACT_KEY_LABEL = "E";
    private const string PROMPT_OPEN = "Ouvrir la porte";
    private const string PROMPT_CLOSE = "Fermer la porte";
    private const string PROMPT_LOCKED = "Verrouillée";

    [SerializeField] private Transform doorTransform;
    [SerializeField] private float openAngleY = 90f;
    [SerializeField] private float doorSpeed = 4f;
    [SerializeField] private bool startOpen = false;
    [SerializeField] private bool startLocked = false;

    [Header("Sons")]
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 1f;

    [SerializeField] private GameHUDController hud;

    [Header("Conditions d'ouverture")]
    [SerializeField] private bool requiresAllDogsFreed = false;
    [SerializeField] private CageManager cageManager;

    private bool isOpen;
    private bool isLocked;
    private bool isPlayerNearby;
    private bool wasDialogueOpen;
    private float nextInteractTime;
    private AudioSource audioSource;

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    void Awake()
    {
        isLocked = startLocked;
    }

    public void SetLocked(bool locked)
    {
        isLocked = locked;
    }

    public void Open()
    {
        if (isOpen) return;

        isOpen = true;
        PlayDoorSound();
    }

    void Start()
    {
        if (hud == null)
            hud = FindFirstObjectByType<GameHUDController>();

        if (cageManager == null)
            cageManager = FindFirstObjectByType<CageManager>();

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

        Quaternion target = isOpen ? openedRotation : closedRotation;
        doorTransform.localRotation = Quaternion.Slerp(
            doorTransform.localRotation,
            target,
            doorSpeed * Time.deltaTime
        );

        if (!isPlayerNearby) return;

        bool dialogueOpen = hud != null && hud.IsDialogueOpen();

        if (wasDialogueOpen && !dialogueOpen)
            nextInteractTime = Time.time + 0.35f;

        wasDialogueOpen = dialogueOpen;

        if (dialogueOpen)
        {
            if (hud != null)
                hud.HidePrompt();

            return;
        }

        // Certaines portes nécessitent que tous les chiens soient libérés.
        if (requiresAllDogsFreed &&
            (cageManager == null || !cageManager.AllDogsFreed))
        {
            if (hud != null)
            {
                hud.ShowPrompt(INTERACT_KEY_LABEL, PROMPT_LOCKED);

                if (Time.time >= nextInteractTime &&
                    Input.GetKeyDown(INTERACT_KEY))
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
            string prompt = isLocked
                ? PROMPT_LOCKED
                : (isOpen ? PROMPT_CLOSE : PROMPT_OPEN);

            hud.ShowPrompt(INTERACT_KEY_LABEL, prompt);
        }

        if (isLocked) return;

        if (Time.time >= nextInteractTime &&
            Input.GetKeyDown(INTERACT_KEY))
        {
            isOpen = !isOpen;
            PlayDoorSound();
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
