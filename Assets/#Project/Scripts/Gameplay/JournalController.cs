using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public enum LogCategory
{
    Info,
    Dialogue
}

public struct LogEntry
{
    public LogCategory category;
    public string speaker;
    public string message;
}

[RequireComponent(typeof(UIDocument))]
public class JournalController : MonoBehaviour
{
    private const KeyCode JOURNAL_KEY = KeyCode.J;
    private const string FILTER_ALL = "ALL";
    private const string FILTER_DIALOGUE = "DIALOGUE";
    private const string FILTER_INFO = "INFO";
    private const string EMPTY_JOURNAL_TEXT = "Aucune entrée enregistrée.";

    private VisualElement journalOverlay;
    private ScrollView journalList;
    private Button tabAllBtn;
    private Button tabDialogueBtn;
    private Button tabInfoBtn;
    private Button closeJournalBtn;

    private List<LogEntry> entries = new List<LogEntry>();
    private bool isJournalOpen = false;
    private string activeFilter = FILTER_ALL;

    void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        journalOverlay = root.Q<VisualElement>("JournalOverlay");
        journalList = root.Q<ScrollView>("JournalList");
        tabAllBtn = root.Q<Button>("TabAllBtn");
        tabDialogueBtn = root.Q<Button>("TabDialogueBtn");
        tabInfoBtn = root.Q<Button>("TabInfoBtn");
        closeJournalBtn = root.Q<Button>("CloseJournalBtn");

        journalOverlay.style.display = DisplayStyle.None;

        tabAllBtn.clicked += () => SetFilter(FILTER_ALL);
        tabDialogueBtn.clicked += () => SetFilter(FILTER_DIALOGUE);
        tabInfoBtn.clicked += () => SetFilter(FILTER_INFO);
        closeJournalBtn.clicked += ToggleJournal;
    }

    void Update()
    {
        // Ouvrir / fermer le Journal avec J (si le jeu tourne ou si c'est le Journal lui-même qui pause)
        if (Input.GetKeyDown(JOURNAL_KEY) && (isJournalOpen || Time.timeScale > 0f))
        {
            ToggleJournal();
        }
    }

    public void AddEntry(LogCategory category, string speaker, string message)
    {
        LogEntry entry = new LogEntry
        {
            category = category,
            speaker = speaker,
            message = message
        };
        entries.Add(entry);
    }

    private void ToggleJournal()
    {
        isJournalOpen = !isJournalOpen;

        if (isJournalOpen)
        {
            journalOverlay.style.display = DisplayStyle.Flex;
            Time.timeScale = 0f;
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
            RefreshUI();
        }
        else
        {
            journalOverlay.style.display = DisplayStyle.None;
            Time.timeScale = 1f;
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;
        }
    }

    private void SetFilter(string filter)
    {
        activeFilter = filter;
        RefreshUI();
    }

    private void RefreshUI()
    {
        journalList.Clear();

        UpdateTabStyle(tabAllBtn, activeFilter == FILTER_ALL);
        UpdateTabStyle(tabDialogueBtn, activeFilter == FILTER_DIALOGUE);
        UpdateTabStyle(tabInfoBtn, activeFilter == FILTER_INFO);

        int shownCount = 0;

        // Affichage du plus récent au plus ancien
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            LogEntry entry = entries[i];

            if (activeFilter == FILTER_DIALOGUE && entry.category != LogCategory.Dialogue) continue;
            if (activeFilter == FILTER_INFO && entry.category != LogCategory.Info) continue;

            Label line = new Label("[" + entry.speaker + "] " + entry.message);
            line.style.color = new Color(0.93f, 0.91f, 0.85f);
            line.style.fontSize = 16;
            line.style.whiteSpace = WhiteSpace.Normal;
            line.style.marginBottom = 10;
            line.style.paddingBottom = 8;
            line.style.borderBottomWidth = 1;
            line.style.borderBottomColor = new Color(0.76f, 0.73f, 0.66f, 0.22f);

            journalList.Add(line);
            shownCount++;
        }

        if (shownCount == 0)
        {
            Label emptyLabel = new Label(EMPTY_JOURNAL_TEXT);
            emptyLabel.style.color = new Color(0.76f, 0.73f, 0.66f, 0.65f);
            emptyLabel.style.fontSize = 15;
            journalList.Add(emptyLabel);
        }
    }

    private void UpdateTabStyle(Button tab, bool isActive)
    {
        if (isActive)
        {
            tab.style.backgroundColor = new Color(0.91f, 0.88f, 0.81f);
            tab.style.color = new Color(0.05f, 0.05f, 0.06f);
        }
        else
        {
            tab.style.backgroundColor = new Color(1f, 1f, 1f, 0.05f);
            tab.style.color = new Color(0.93f, 0.91f, 0.85f);
        }
    }
}
