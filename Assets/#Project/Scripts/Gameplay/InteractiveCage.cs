using UnityEngine;

public class InteractiveCage : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";
    private const KeyCode INTERACT_KEY = KeyCode.Space;
    private const string INTERACT_KEY_LABEL = "SPACE";
    private const float PROGRESS_PER_PRESS = 1f;
    private const float EXTRA_DECAY_AT_END = 1.5f;
    private const KeyCode EXAMINE_KEY = KeyCode.E;
    private const string EXAMINE_KEY_LABEL = "E";
    private const string PLAYER_SPEAKER = "Moi";
    private const string PROMPT_EXAMINE = "Examiner le cadenas";
    private const string PROMPT_FORCE_LOCK = "Forcer le cadenas";
    private const string PROMPT_FREE_DOG = "Libérer le chien";


    [SerializeField] private bool requiresKey = false;
    [SerializeField] private string missingKeyDialogue = "Le cadenas ne bouge pas. Il doit y avoir une clé cachée dans la cage.";

    [SerializeField] private bool isPlayerStartCage = false;

    [SerializeField] private Transform doorTransform;     
    [SerializeField] private GameObject lockObject;       
    [SerializeField] private GameObject prisonerDog;      

    [SerializeField] private GameHUDController hud;
    [SerializeField] private CageManager cageManager;

    [SerializeField] private int pressesNeeded = 16;      // Nombre d'appuis sur Espace pour casser le cadenas
    [SerializeField] private float decaySpeed = 3.0f;     // La barre redescend si on ne spamme pas assez vite
    [SerializeField] private float openAngleY = -110f;    // Angle d'ouverture de la porte
    [SerializeField] private float doorOpenSpeed = 4f;
    [SerializeField] private float prisonerDestroyDelay = 2.5f; // Délai avant que le chien libéré disparaisse

    [SerializeField] private string prisonerDialogue = "Merci ! Occupe-toi de libérer un autre chien !";

    private float currentProgress = 0f;
    private bool isUnlocked = false;
    private bool isPlayerNearby = false;
    private bool hasKey = false;

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    public void GiveKey()
    {
        hasKey = true;
    }


    void Start()
    {
        if (doorTransform != null)
        {
            closedRotation = doorTransform.localRotation;
            openedRotation = closedRotation * Quaternion.Euler(0f, openAngleY, 0f);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // Si cage déjà déverrouillée, la porte pivote
        if (isUnlocked)
        {
            if (doorTransform != null)
            {
                doorTransform.localRotation = Quaternion.Slerp(doorTransform.localRotation, openedRotation, doorOpenSpeed * Time.deltaTime);
            }
            return;
        }

        // Pas d'interaction si joueur loin ou dialogue ouvert
        if (!isPlayerNearby) return;
        if (hud != null && hud.IsDialogueOpen()) return;


        // Si la cage demande une clé que le joueur n'a pas encore
        if (requiresKey && !hasKey)
        {
            if (hud != null)
            {
                hud.ShowPrompt(EXAMINE_KEY_LABEL, PROMPT_EXAMINE);

                if (Input.GetKeyDown(EXAMINE_KEY))
                {
                    hud.HidePrompt();
                    hud.ShowDialogue(PLAYER_SPEAKER, missingKeyDialogue);
                }
            }
            return;
        }


        // Progression redescend avec résistance accrue vers la fin
        if (currentProgress > 0f)
        {
            float currentRatio = currentProgress / pressesNeeded;
            float currentDecay = decaySpeed + currentRatio * EXTRA_DECAY_AT_END;
            currentProgress -= currentDecay * Time.deltaTime;
            if (currentProgress < 0f)
            {
                currentProgress = 0f;
            }
        }

        // Appui sur Espace => la barre monte
        if (Input.GetKeyDown(INTERACT_KEY))
        {
            currentProgress += PROGRESS_PER_PRESS;
        }

        // MAJ de l'affichage
        if (hud != null)
        {
            string promptText = PROMPT_FREE_DOG;
            if (isPlayerStartCage)
            {
                promptText = PROMPT_FORCE_LOCK;
            }

            float ratio = currentProgress / pressesNeeded;
            hud.ShowPrompt(INTERACT_KEY_LABEL, promptText, ratio);
        }

        // Cadenas cassé
        if (currentProgress >= pressesNeeded)
        {
            UnlockCage();
        }
    }

    private void UnlockCage()
    {
        isUnlocked = true;

        if (hud != null)
        {
            hud.HidePrompt();
        }

        // Cadenas disparait
        if (lockObject != null)
        {
            lockObject.SetActive(false);
        }

        // On désactive le collider de la porte pour pouvoir sortir
        if (doorTransform != null)
        {
            Collider doorCol = doorTransform.GetComponent<Collider>();
            if (doorCol != null)
            {
                doorCol.enabled = false;
            }
        }

        if (isPlayerStartCage)
        {
            if (cageManager != null)
            {
                cageManager.OnPlayerEscapedStartCage();
            }
        }
        else
        {
            if (prisonerDog != null)
            {
                Destroy(prisonerDog, prisonerDestroyDelay);
            }

            if (cageManager != null)
            {
                cageManager.OnPrisonerDogFreed(prisonerDialogue);
            }
        }
    }

    // Détection automatique quand le chien s'approche d'une cage 
    void OnTriggerEnter(Collider other)
    {
        if (isUnlocked) return;

        if (other.CompareTag(PLAYER_TAG))
        {
            isPlayerNearby = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (isUnlocked) return;

        if (other.CompareTag(PLAYER_TAG))
        {
            isPlayerNearby = false;
            currentProgress = 0f;

            if (hud != null)
            {
                hud.HidePrompt();
            }
        }
    }
}
