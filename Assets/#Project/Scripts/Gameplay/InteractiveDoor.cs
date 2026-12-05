using UnityEngine;

// Porte qui s'ouvre / se ferme avec la touche E quand le joueur est proche.
// Même principe que InteractiveCage : zone Trigger + tag "Player" + message via GameHUDController.
// Un son est joué à l'ouverture et à la fermeture.
//
// Structure conseillée dans la hiérarchie (prefab "Door_X_Grp" dégroupé) :
//   Door_X_Grp             (ce script + BoxCollider "Is Trigger" plus grand que la porte)
//     Door_X_Frame         (le cadre, fixe)
//     hinge_pivot          (objet vide placé sur la charnière) <- doorTransform
//       Door_X_Door        (le battant)
public class InteractiveDoor : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";
    private const KeyCode INTERACT_KEY = KeyCode.E;
    private const string INTERACT_KEY_LABEL = "E";
    private const string PROMPT_OPEN = "Ouvrir la porte";
    private const string PROMPT_CLOSE = "Fermer la porte";
    private const string PROMPT_LOCKED = "Verrouillée";

    [SerializeField] private Transform doorTransform;   // la partie qui pivote (le pivot placé sur la charnière)
    [SerializeField] private float openAngleY = 90f;    // angle d'ouverture (mets -90 si elle s'ouvre dans le mauvais sens)
    [SerializeField] private float doorSpeed = 4f;      // vitesse d'ouverture / fermeture
    [SerializeField] private bool startOpen = false;
    [SerializeField] private bool startLocked = false;   // porte verrouillée au départ (ex. porte de sortie)

    [Header("Sons")]
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 1f;

    [SerializeField] private GameHUDController hud;     // trouvé automatiquement si laissé vide

    private bool isOpen;
    private bool isLocked;
    private bool isPlayerNearby;
    private AudioSource audioSource;

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    void Awake()
    {
        isLocked = startLocked;
    }

    // Verrouille / déverrouille la porte depuis un autre script
    public void SetLocked(bool locked)
    {
        isLocked = locked;
    }

    // Ouvre la porte depuis un autre script (avec le son)
    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        PlayDoorSound();
    }

    void Start()
    {
        if (hud == null)
        {
            hud = FindFirstObjectByType<GameHUDController>();
        }

        if (doorTransform == null)
        {
            doorTransform = transform;
        }

        closedRotation = doorTransform.localRotation;
        openedRotation = closedRotation * Quaternion.Euler(0f, openAngleY, 0f);

        isOpen = startOpen;
        if (isOpen)
        {
            doorTransform.localRotation = openedRotation;
        }

        SetupAudio();
    }

    // Crée un AudioSource 3D (le son vient de la porte) s'il n'y en a pas déjà un
    private void SetupAudio()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 2f;
        audioSource.maxDistance = 15f;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // La porte tourne en douceur vers son état voulu
        Quaternion target = isOpen ? openedRotation : closedRotation;
        doorTransform.localRotation = Quaternion.Slerp(doorTransform.localRotation, target, doorSpeed * Time.deltaTime);

        // Pas d'interaction si le joueur est loin ou si un dialogue est ouvert
        if (!isPlayerNearby) return;
        if (hud != null && hud.IsDialogueOpen()) return;

        if (hud != null)
        {
            hud.ShowPrompt(INTERACT_KEY_LABEL, isLocked ? PROMPT_LOCKED : (isOpen ? PROMPT_CLOSE : PROMPT_OPEN));
        }

        if (isLocked) return;

        if (Input.GetKeyDown(INTERACT_KEY))
        {
            isOpen = !isOpen;
            PlayDoorSound();
        }
    }

    private void PlayDoorSound()
    {
        AudioClip clip = isOpen ? openSound : closeSound;
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip, soundVolume);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PLAYER_TAG))
        {
            isPlayerNearby = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(PLAYER_TAG))
        {
            isPlayerNearby = false;

            if (hud != null)
            {
                hud.HidePrompt();
            }
        }
    }
}
