using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Permet d'inspecter un objet ou un corps dans le decor avec la touche E
/// et d'afficher une replique coherente dans le GameHUD existant.
/// Verifie le meme etage, une distance courte au sol et l'absence de mur entre les deux.
/// </summary>
public class InspectableProp : MonoBehaviour
{
    private const float MAX_VERTICAL_DELTA = 1.1f;
    private const float MAX_EFFECTIVE_RANGE = 1.55f;

    [Header("Interaction")]
    [SerializeField] private float interactRange = 1.5f;
    [SerializeField] private string promptKey = GameTexts.KEY_INTERACT;
    [SerializeField] private string promptMessage = GameTexts.PROMPT_INSPECT;

    [Header("Dialogue")]
    [SerializeField] private bool useCorpseSequence = true;
    [SerializeField] private string speakerName = GameTexts.SPEAKER_PLAYER;
    [TextArea(2, 4)]
    [SerializeField] private string dialogueText = GameTexts.DLG_INSPECT_DEFAULT;

    private static InspectableProp activeOwner;
    private static float nextInteractTime;
    private static int discoveredCorpseCount;
    private static bool sceneHookRegistered;

    private GameHUDController hud;
    private Transform playerTransform;
    private bool wasDialogueOpen;
    private bool alreadyInspected;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        activeOwner = null;
        nextInteractTime = 0f;
        discoveredCorpseCount = 0;
        sceneHookRegistered = false;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        activeOwner = null;
        nextInteractTime = 0f;
        discoveredCorpseCount = 0;
    }

    private void Awake()
    {
        if (!sceneHookRegistered)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            sceneHookRegistered = true;
        }
    }

    private void Start()
    {
        hud = FindAnyObjectByType<GameHUDController>();
        DogController dog = FindAnyObjectByType<DogController>();
        if (dog != null)
        {
            playerTransform = dog.transform;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f || hud == null || playerTransform == null) return;

        bool dialogueOpen = hud.IsDialogueOpen();
        if (wasDialogueOpen && !dialogueOpen)
        {
            // Evite de rouvrir instantanement le dialogue avec la meme pression sur E
            nextInteractTime = Time.time + 0.35f;
        }
        wasDialogueOpen = dialogueOpen;

        if (dialogueOpen)
        {
            ReleasePrompt();
            return;
        }

        bool inRange = IsPlayerInValidRange(out float horizDist);

        if (inRange)
        {
            if (activeOwner == null || activeOwner == this ||
                horizDist < HorizontalDistance(playerTransform.position, activeOwner.transform.position))
            {
                activeOwner = this;
                hud.ShowPrompt(promptKey, promptMessage);
            }

            if (activeOwner == this && Time.time >= nextInteractTime && Input.GetKeyDown(KeyCode.E))
            {
                ReleasePrompt();
                hud.ShowDialogue(GetContextualSpeaker(), GetContextualDialogue());
            }
        }
        else if (activeOwner == this)
        {
            ReleasePrompt();
        }
    }

    private string GetContextualSpeaker()
    {
        return useCorpseSequence ? GameTexts.SPEAKER_PLAYER : speakerName;
    }

    private string GetContextualDialogue()
    {
        if (!useCorpseSequence)
        {
            return dialogueText;
        }

        if (alreadyInspected)
        {
            return GameTexts.DLG_CORPSE_REPEAT;
        }

        alreadyInspected = true;
        discoveredCorpseCount++;
        return discoveredCorpseCount == 1
            ? GameTexts.DLG_CORPSE_FIRST
            : GameTexts.DLG_CORPSE_SECOND;
    }

    private bool IsPlayerInValidRange(out float horizDist)
    {
        Vector3 pPos = playerTransform.position;
        Vector3 myPos = transform.position;
        horizDist = HorizontalDistance(pPos, myPos);

        // 1. Meme etage obligatoire (bloque declenchement depuis l'etage en dessous/au-dessus)
        if (Mathf.Abs(pPos.y - myPos.y) > MAX_VERTICAL_DELTA)
        {
            return false;
        }

        // 2. Rayon horizontal court pour ne pas deborder sur les portes/cages voisines
        float effectiveRange = Mathf.Min(interactRange, MAX_EFFECTIVE_RANGE);
        if (horizDist > effectiveRange)
        {
            return false;
        }

        // 3. Verifie qu'aucun mur ou porte fermee ne separe le joueur du corps
        Vector3 origin = pPos + Vector3.up * 0.45f;
        Vector3 target = myPos + Vector3.up * 0.35f;
        if (Physics.Linecast(origin, target, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            Transform hitTf = hit.transform;
            if (hitTf != playerTransform && !hitTf.IsChildOf(playerTransform) &&
                hitTf != transform && !hitTf.IsChildOf(transform))
            {
                return false;
            }
        }

        return true;
    }

    private static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    private void ReleasePrompt()
    {
        if (activeOwner == this)
        {
            if (hud != null) hud.HidePrompt();
            activeOwner = null;
        }
    }

    private void OnDisable()
    {
        ReleasePrompt();
    }
}
