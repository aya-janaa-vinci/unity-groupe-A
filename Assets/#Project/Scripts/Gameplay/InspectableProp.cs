using UnityEngine;

/// <summary>
/// Permet d'inspecter un objet ou un corps dans le decor avec la touche E
/// et d'afficher une replique dans le GameHUD existant.
/// </summary>
public class InspectableProp : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactRange = 2.5f;
    [SerializeField] private string promptKey = GameTexts.KEY_INTERACT;
    [SerializeField] private string promptMessage = GameTexts.PROMPT_INSPECT;

    [Header("Dialogue")]
    [SerializeField] private string speakerName = GameTexts.SPEAKER_PLAYER;
    [TextArea(2, 4)]
    [SerializeField] private string dialogueText = GameTexts.DLG_INSPECT_DEFAULT;

    private static InspectableProp activeOwner;
    private static float nextInteractTime;

    private GameHUDController hud;
    private Transform playerTransform;
    private bool wasDialogueOpen;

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
        if (hud == null || playerTransform == null) return;

        bool dialogueOpen = hud.IsDialogueOpen();
        if (wasDialogueOpen && !dialogueOpen)
        {
            // Evite de rouvrir instantanement le dialogue avec la meme pression sur E
            nextInteractTime = Time.time + 0.35f;
        }
        wasDialogueOpen = dialogueOpen;

        float dist = Vector3.Distance(playerTransform.position, transform.position);
        bool inRange = dist <= interactRange;

        if (dialogueOpen)
        {
            if (activeOwner == this)
            {
                hud.HidePrompt();
                activeOwner = null;
            }
            return;
        }

        if (inRange)
        {
            if (activeOwner == null || activeOwner == this ||
                dist < Vector3.Distance(playerTransform.position, activeOwner.transform.position))
            {
                activeOwner = this;
                hud.ShowPrompt(promptKey, promptMessage);
            }

            if (activeOwner == this && Time.time >= nextInteractTime && Input.GetKeyDown(KeyCode.E))
            {
                hud.HidePrompt();
                activeOwner = null;
                hud.ShowDialogue(speakerName, dialogueText);
            }
        }
        else if (activeOwner == this)
        {
            hud.HidePrompt();
            activeOwner = null;
        }
    }

    private void OnDisable()
    {
        if (activeOwner == this)
        {
            if (hud != null) hud.HidePrompt();
            activeOwner = null;
        }
    }
}
