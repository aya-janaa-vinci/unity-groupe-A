using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameHUDController : MonoBehaviour
{
    private const string OBJECTIVE_LOG_SPEAKER = "Objectif";
    private const KeyCode DIALOGUE_KEY = KeyCode.E;
    private const KeyCode OBJECTIVE_KEY = KeyCode.Tab;
    private const float DIALOGUE_INPUT_DELAY = 0.4f;
    private const float MAX_PERCENT = 100f;
    private const float OBJECTIVE_FADE_DURATION = 0.8f;

    [SerializeField] private float objectiveDisplayDuration = 5f;
    [SerializeField] private float lettersPerSecond = 40f;

    private JournalController journal;
    private VisualElement objectiveBox;
    private Label objectiveLabel;

    private VisualElement counterBox;
    private Label counterLabel;

    private VisualElement promptBox;
    private Label promptLabel;
    private Label promptKeyLabel;
    private VisualElement progressBg;
    private VisualElement progressFill;

    private VisualElement dialogueBox;
    private Label speakerLabel;
    private Label dialogueLabel;
    private Label continueHint;

    // Timer pour cacher l'objectif après n secondes
    private float objectiveTimer;
    private bool hasObjective;
    private float objectiveOpacity = 0f;

    // État du texte lettre par lettre
    private bool isDialogueOpen;
    private string fullDialogueText = "";
    private float shownCharacters;
    private float dialogueLockTimer;

    public bool IsDialogueOpen()
    {
        return isDialogueOpen;
    }

    void OnEnable()
    {
        journal = GetComponent<JournalController>();

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        objectiveBox = root.Q<VisualElement>("ObjectiveBox");
        objectiveLabel = root.Q<Label>("ObjectiveLabel");

        counterBox = root.Q<VisualElement>("CounterBox");
        counterLabel = root.Q<Label>("CounterLabel");

        promptBox = root.Q<VisualElement>("PromptBox");
        promptLabel = root.Q<Label>("PromptLabel");
        promptKeyLabel = root.Q<Label>("PromptKeyLabel");
        progressBg = root.Q<VisualElement>("ProgressBg");
        progressFill = root.Q<VisualElement>("ProgressFill");

        dialogueBox = root.Q<VisualElement>("DialogueBox");
        speakerLabel = root.Q<Label>("SpeakerLabel");
        dialogueLabel = root.Q<Label>("DialogueLabel");
        continueHint = root.Q<Label>("ContinueHint");

        // Au démarrage, on cache les boîtes inutiles
        objectiveBox.style.display = DisplayStyle.None;
        counterBox.style.display = DisplayStyle.None;
        promptBox.style.display = DisplayStyle.None;
        dialogueBox.style.display = DisplayStyle.None;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        
        
        // 1. Rappel manuel de l'objectif avec Tab
        if (hasObjective && Input.GetKeyDown(OBJECTIVE_KEY))
        {
            objectiveBox.style.display = DisplayStyle.Flex;
            objectiveOpacity = 1f;
            objectiveBox.style.opacity = objectiveOpacity;
            objectiveTimer = objectiveDisplayDuration;
        }

        // 2. Compte à rebours puis fondu progressif (fade-out)
        if (objectiveTimer > 0f)
        {
            objectiveTimer -= Time.deltaTime;
        }
        else if (objectiveOpacity > 0f)
        {
            objectiveOpacity -= Time.deltaTime / OBJECTIVE_FADE_DURATION;
            if (objectiveOpacity <= 0f)
            {
                objectiveOpacity = 0f;
                objectiveBox.style.display = DisplayStyle.None;
            }
            objectiveBox.style.opacity = objectiveOpacity;
}


        // 3. Animation du dialogue 
        if (isDialogueOpen)
        {
            if (dialogueLockTimer > 0f)
            {
                dialogueLockTimer -= Time.deltaTime;
            }

            if (shownCharacters < fullDialogueText.Length)
            {
                shownCharacters += lettersPerSecond * Time.deltaTime;
                int count = Mathf.Min((int)shownCharacters, fullDialogueText.Length);
                dialogueLabel.text = fullDialogueText.Substring(0, count);

                // Appuyer sur E pendant l'écriture affiche tout le texte d'un coup (après délai anti-skip)
                if (dialogueLockTimer <= 0f && Input.GetKeyDown(DIALOGUE_KEY))
                {
                    shownCharacters = fullDialogueText.Length;
                    dialogueLabel.text = fullDialogueText;
                }
            }
            else
            {
                continueHint.style.visibility = Visibility.Visible;

                // Appuyer sur E quand le texte est fini ferme la boîte
                if (dialogueLockTimer <= 0f && Input.GetKeyDown(DIALOGUE_KEY))
                {
                    isDialogueOpen = false;
                    dialogueBox.style.display = DisplayStyle.None;
                }
            }
        }
    }

    public void ShowObjective(string objectiveText)
    {

        if (journal != null)
        {
            journal.AddEntry(LogCategory.Info, OBJECTIVE_LOG_SPEAKER, objectiveText);
        }

        hasObjective = true;
        objectiveLabel.text = objectiveText;
        objectiveOpacity = 1f;
        objectiveBox.style.opacity = objectiveOpacity;
        objectiveBox.style.display = DisplayStyle.Flex;
        objectiveTimer = objectiveDisplayDuration;

    }

    public void UpdateCounter(int freedCount, int totalCount)
    {
        counterBox.style.display = DisplayStyle.Flex;
        counterLabel.text = "Chiens libérés : " + freedCount + " / " + totalCount;
    }

    // Version simple (sans barre de progression)
    public void ShowPrompt(string keyName, string message)
    {
        promptBox.style.display = DisplayStyle.Flex;
        promptKeyLabel.text = keyName;
        promptLabel.text = message;
        progressBg.style.display = DisplayStyle.None;
    }

    // Version avec barre de progression
    public void ShowPrompt(string keyName, string message, float progress01)
    {
        promptBox.style.display = DisplayStyle.Flex;
        promptKeyLabel.text = keyName;
        promptLabel.text = message;
        progressBg.style.display = DisplayStyle.Flex;
        float percent = Mathf.Clamp01(progress01) * MAX_PERCENT;
        progressFill.style.width = Length.Percent(percent);
    }

    public void HidePrompt()
    {
        promptBox.style.display = DisplayStyle.None;
    }

    public void ShowDialogue(string speaker, string message)
    {
        if(journal != null)
        {
            journal.AddEntry(LogCategory.Dialogue, speaker, message);
        }

        isDialogueOpen = true;
        fullDialogueText = message;
        shownCharacters = 0f;
        dialogueLockTimer = DIALOGUE_INPUT_DELAY;

        speakerLabel.text = speaker;
        dialogueLabel.text = "";
        continueHint.style.visibility = Visibility.Hidden;
        dialogueBox.style.display = DisplayStyle.Flex;
    }
}
