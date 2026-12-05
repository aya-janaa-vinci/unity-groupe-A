
using System.Collections;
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

    [Header("Cle")]
    [SerializeField] private bool requiresKey = false;
    [SerializeField] private string missingKeyDialogue =
        "Hmm, on dirait qu'il faut une clé spéciale pour ouvrir cette cage.";
    [SerializeField] private string missingKeySecondDialogue =
        "Où peut-elle bien être ?!";

    [Header("Cage")]
    [SerializeField] private bool isPlayerStartCage = false;
    [SerializeField] private Transform doorTransform;
    [SerializeField] private GameObject lockObject;
    [SerializeField] private GameObject prisonerDog;
    [SerializeField] private Transform rallyPoint;

    [Header("References")]
    [SerializeField] private GameHUDController hud;
    [SerializeField] private CageManager cageManager;

    [Header("Ouverture")]
    [SerializeField] private int pressesNeeded = 16;
    [SerializeField] private float decaySpeed = 3.0f;
    [SerializeField] private float openAngleY = -110f;
    [SerializeField] private float doorOpenSpeed = 4f;
    [SerializeField] private float prisonerDestroyDelay = 2.5f;

    [Header("Dialogue du chien libere")]
    [SerializeField] private string prisonerDialogue =
        "Merci ! Occupe-toi de libérer un autre chien !";

    private float currentProgress = 0f;
    private bool isUnlocked = false;
    private bool isPlayerNearby = false;
    private bool hasKey = false;
    private bool missingKeyDialogueStarted = false;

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
            openedRotation = closedRotation *
                Quaternion.Euler(0f, openAngleY, 0f);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (isUnlocked)
        {
            if (doorTransform != null)
            {
                doorTransform.localRotation = Quaternion.Slerp(
                    doorTransform.localRotation,
                    openedRotation,
                    doorOpenSpeed * Time.deltaTime
                );
            }
            return;
        }

        if (!isPlayerNearby) return;
        if (hud != null && hud.IsDialogueOpen()) return;

        // Cage necessitant une cle
        if (requiresKey && !hasKey)
        {
            if (!missingKeyDialogueStarted && hud != null)
            {
                hud.ShowPrompt(
                    EXAMINE_KEY_LABEL,
                    PROMPT_EXAMINE
                );

                if (Input.GetKeyDown(EXAMINE_KEY))
                {
                    missingKeyDialogueStarted = true;
                    hud.HidePrompt();

                    StartCoroutine(ShowMissingKeyDialogues());
                }
            }

            return;
        }

        // La progression redescend si le joueur ne spamme pas assez vite
        if (currentProgress > 0f)
        {
            float currentRatio = currentProgress / pressesNeeded;
            float currentDecay =
                decaySpeed + currentRatio * EXTRA_DECAY_AT_END;

            currentProgress -= currentDecay * Time.deltaTime;

            if (currentProgress < 0f)
            {
                currentProgress = 0f;
            }
        }

        // Appui sur Espace
        if (Input.GetKeyDown(INTERACT_KEY))
        {
            currentProgress += PROGRESS_PER_PRESS;
        }

        // Affichage de la progression
        if (hud != null)
        {
            string promptText = isPlayerStartCage
                ? PROMPT_FORCE_LOCK
                : PROMPT_FREE_DOG;

            float ratio = currentProgress / pressesNeeded;

            hud.ShowPrompt(
                INTERACT_KEY_LABEL,
                promptText,
                ratio
            );
        }

        if (currentProgress >= pressesNeeded)
        {
            UnlockCage();
        }
    }

    private IEnumerator ShowMissingKeyDialogues()
    {
        if (hud == null) yield break;

        // Premier dialogue
        hud.ShowDialogue(
            PLAYER_SPEAKER,
            missingKeyDialogue
        );

        while (hud.IsDialogueOpen())
        {
            yield return null;
        }

        // Deuxieme dialogue
        hud.ShowDialogue(
            PLAYER_SPEAKER,
            missingKeySecondDialogue
        );

        while (hud.IsDialogueOpen())
        {
            yield return null;
        }
    }

    private void UnlockCage()
    {
        isUnlocked = true;

        if (hud != null)
        {
            hud.HidePrompt();
        }

        if (lockObject != null)
        {
            lockObject.SetActive(false);
        }

        if (doorTransform != null)
        {
            Collider doorCol =
                doorTransform.GetComponent<Collider>();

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
                if(rallyPoint != null)
                {
                    StartCoroutine(TeleportPrisonerAfterDelay());
                }
                else
                {
                    Destroy(prisonerDog, prisonerDestroyDelay);
                }
                
            }

            if (cageManager != null)
            {
                cageManager.OnPrisonerDogFreed(prisonerDialogue);
            }
        }
    }
    private IEnumerator TeleportPrisonerAfterDelay()
    {
        yield return new WaitForSeconds(prisonerDestroyDelay);

        if (prisonerDog != null && rallyPoint != null)
        {
            prisonerDog.transform.SetParent(null);
            prisonerDog.transform.SetPositionAndRotation(rallyPoint.position, rallyPoint.rotation);
        }
    }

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
