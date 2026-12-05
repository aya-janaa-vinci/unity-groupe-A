
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CageManager : MonoBehaviour
{
    private const string CREDITS_SCENE_NAME = "credits_scene";
    private const KeyCode DEBUG_CREDITS_KEY = KeyCode.C;

    [SerializeField] private GameHUDController hud;
    [SerializeField] private int totalDogsToFree = 3;
    [SerializeField] private bool enableDebugCreditsKey = true;
    [SerializeField] private Phase3Director phase3;
    private int freedDogs = 0;
    private readonly List<string> remainingFreedLines = new List<string>();

    public bool StartCageEscaped { get; private set; }
    public bool DilemmaDone { get; private set; }
    public int FreedDogsCount => freedDogs;
    public bool HasFreedAnyDog => freedDogs > 0;
    public bool AllDogsFreed => freedDogs >= totalDogsToFree;

    void Start()
    {
        if (hud != null)
        {
            hud.ShowObjective(GameTexts.OBJ_ESCAPE_START_CAGE);
        }

        if (phase3 == null) phase3 = FindFirstObjectByType<Phase3Director>();
    }

    void Update()
    {
        if (enableDebugCreditsKey &&
            Time.timeScale > 0f &&
            Input.GetKeyDown(DEBUG_CREDITS_KEY))
        {
            LoadCredits();
        }
    }

    // Joueur casse le cadenas de sa propre cage
    public void OnPlayerEscapedStartCage()
    {
        StartCageEscaped = true;

        if (hud != null)
        {
            hud.ShowDialogue(GameTexts.SPEAKER_PLAYER, GameTexts.DLG_ESCAPED_START_CAGE);
            hud.ShowObjective(GameTexts.OBJ_FIND_EXIT);
        }
    }

    public void ShowHesitationDialogue()
    {
        if (hud != null)
        {
            hud.ShowDialogue(GameTexts.SPEAKER_PLAYER, GameTexts.DLG_HESITATION);
        }
    }

    // Première réplique du dilemme
    public void OnExitDilemma()
    {
        if (DilemmaDone || AllDogsFreed) return;

        DilemmaDone = true;

        if (hud != null)
        {
            hud.ShowDialogue(GameTexts.SPEAKER_PLAYER, GameTexts.DLG_EXIT_DILEMMA);
            hud.ShowObjective(GameTexts.OBJ_FREE_OTHER_DOGS);
            hud.UpdateCounter(freedDogs, totalDogsToFree);
        }
    }

    // Rappel court si le joueur arrive a la sortie avec 1..N-1 chiens deja liberes
    public void ShowStillDogsLeftDialogue()
    {
        if (AllDogsFreed) return;

        DilemmaDone = true;

        if (hud != null)
        {
            hud.ShowDialogue(GameTexts.SPEAKER_PLAYER, GameTexts.DLG_EXIT_STILL_DOGS_LEFT);
            hud.ShowObjective(GameTexts.OBJ_FREE_OTHER_DOGS);
            hud.UpdateCounter(freedDogs, totalDogsToFree);
        }
    }

    // Deuxième réplique après avoir appuyé sur E
    public void ShowRiskoussDialogue()
    {
        if (hud != null)
        {
            hud.ShowDialogue(GameTexts.SPEAKER_PLAYER, GameTexts.DLG_RIKSOU_RESCUE);
        }
    }

    // Joueur libère un autre chien

    public void OnPrisonerDogFreed(string dogLine)
    {
        freedDogs++;

        bool wasBeforeDilemma = !DilemmaDone;
        if (wasBeforeDilemma)
        {
            DilemmaDone = true;
        }

        bool isDefaultLine = string.IsNullOrEmpty(dogLine) || dogLine == GameTexts.DLG_PRISONER_DEFAULT;
        string chosenLine;
        if (!isDefaultLine)
        {
            chosenLine = dogLine;
        }
        else if (AllDogsFreed)
        {
            chosenLine = PickLastDogFreedLine();
        }
        else
        {
            chosenLine = PickNextFreedDogLine();
        }

        if (hud != null)
        {
            hud.UpdateCounter(freedDogs, totalDogsToFree);
            hud.ShowDialogue(GameTexts.SPEAKER_FREED_DOG, chosenLine);

            if (AllDogsFreed)
            {
                hud.ShowObjective(
                    "Tous les chiens sont libres, va les retrouver pour vous échapper"
                );
            }
            else if (wasBeforeDilemma)
            {
                hud.ShowObjective(GameTexts.OBJ_FREE_OTHER_DOGS);
            }
        }

        // Démarre la phase 3 uniquement lorsque tous les chiens sont libérés.
        if (freedDogs >= totalDogsToFree && phase3 != null)
        {
            phase3.OnAllDogsFreed();
        }
    }

<<<<<<< HEAD
=======
    private string PickLastDogFreedLine()
    {
        if (GameTexts.LAST_DOG_FREED_LINES == null || GameTexts.LAST_DOG_FREED_LINES.Length == 0)
        {
            return GameTexts.OBJ_ALL_DOGS_FREED;
        }

        return GameTexts.LAST_DOG_FREED_LINES[Random.Range(0, GameTexts.LAST_DOG_FREED_LINES.Length)];
    }
>>>>>>> 0daaf4c1fe86b8029325f0043fd880c5aa3dfcbb

    private string PickNextFreedDogLine()
    {
        if (GameTexts.FREED_DOG_LINES == null || GameTexts.FREED_DOG_LINES.Length == 0)
        {
            return GameTexts.DLG_PRISONER_DEFAULT;
        }

        if (remainingFreedLines.Count == 0)
        {
            remainingFreedLines.AddRange(GameTexts.FREED_DOG_LINES);
        }

        int index = Random.Range(0, remainingFreedLines.Count);
        string line = remainingFreedLines[index];
        remainingFreedLines.RemoveAt(index);
        return line;
    }

    // Lance la scène de crédits
    public void LoadCredits()
    {
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;

        SceneManager.LoadScene(CREDITS_SCENE_NAME);
    }
}
