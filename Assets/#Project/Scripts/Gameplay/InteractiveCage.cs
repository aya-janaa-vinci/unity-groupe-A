
using System.Collections;
using UnityEngine;

public class InteractiveCage : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";
    private const KeyCode INTERACT_KEY = KeyCode.Space;
    private const float PROGRESS_PER_PRESS = 1f;
    private const float EXTRA_DECAY_AT_END = 1.5f;
    private const KeyCode EXAMINE_KEY = KeyCode.E;

    [Header("Cle")]
    [SerializeField] private bool requiresKey = false;
    [SerializeField] private string missingKeyDialogue = GameTexts.DLG_CAGE_NEEDS_KEY_1;
    [SerializeField] private string missingKeySecondDialogue = GameTexts.DLG_CAGE_NEEDS_KEY_2;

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
    [SerializeField] private string prisonerDialogue = GameTexts.DLG_PRISONER_DEFAULT;

    private float currentProgress = 0f;
    private bool isUnlocked = false;
    private bool isPlayerNearby = false;
    private bool hasKey = false;
    private bool missingKeyDialogueStarted = false;
    private bool isShowingMissingKeySequence = false;
    private bool wasDialogueOpen = false;
    private float nextExamineTime = 0f;

    private Quaternion closedRotation;
    private Quaternion openedRotation;

    public bool HasBeenExaminedWithoutKey => missingKeyDialogueStarted;
    public bool IsUnlocked => isUnlocked;
    public bool IsPlayerStartCage => isPlayerStartCage;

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

        bool dialogueOpen = hud != null && hud.IsDialogueOpen();
        if (wasDialogueOpen && !dialogueOpen)
        {
            nextExamineTime = Time.time + 0.35f;
        }
        wasDialogueOpen = dialogueOpen;

        if (dialogueOpen || isShowingMissingKeySequence) return;

        // Cage necessitant une cle (sans cle : 1re decouverte puis rappel court si le joueur revient)
        if (requiresKey && !hasKey)
        {
            if (hud != null)
            {
                hud.ShowPrompt(
                    GameTexts.KEY_INTERACT,
                    GameTexts.PROMPT_EXAMINE_LOCK
                );

                if (Time.time >= nextExamineTime && Input.GetKeyDown(EXAMINE_KEY))
                {
                    hud.HidePrompt();

                    if (!missingKeyDialogueStarted)
                    {
                        missingKeyDialogueStarted = true;
                        StartCoroutine(ShowMissingKeyDialogues());
                    }
                    else
                    {
                        hud.ShowDialogue(
                            GameTexts.SPEAKER_PLAYER,
                            isPlayerStartCage
                                ? GameTexts.DLG_START_CAGE_STILL_NEEDS_KEY
                                : GameTexts.DLG_CAGE_STILL_NEEDS_KEY
                        );
                    }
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
            string promptText;
            if (isPlayerStartCage)
            {
                promptText = GameTexts.PROMPT_FORCE_LOCK;
            }
            else if (requiresKey && hasKey)
            {
                promptText = GameTexts.PROMPT_UNLOCK_WITH_KEY;
            }
            else
            {
                promptText = GameTexts.PROMPT_FREE_DOG;
            }

            float ratio = currentProgress / pressesNeeded;

            hud.ShowPrompt(
                GameTexts.KEY_SPACE,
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

        isShowingMissingKeySequence = true;

        // Premier dialogue
        hud.ShowDialogue(
            GameTexts.SPEAKER_PLAYER,
            missingKeyDialogue
        );

        while (hud.IsDialogueOpen())
        {
            yield return null;
        }

        // Deuxieme dialogue
        hud.ShowDialogue(
            GameTexts.SPEAKER_PLAYER,
            missingKeySecondDialogue
        );

        while (hud.IsDialogueOpen())
        {
            yield return null;
        }

        nextExamineTime = Time.time + 0.35f;
        isShowingMissingKeySequence = false;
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
