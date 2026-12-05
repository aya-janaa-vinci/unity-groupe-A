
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

    public bool StartCageEscaped { get; private set; }
    public bool DilemmaDone { get; private set; }

    public bool AllDogsFreed => freedDogs >= totalDogsToFree;
    void Start()
    {
        if (hud != null)
        {
            hud.ShowObjective("Trouver un moyen de sortir de la cage");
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
            hud.ShowDialogue("Moi", "Vite, je dois trouver la sortie !");
            hud.ShowObjective("Trouver la sortie");
        }
    }

    public void ShowHesitationDialogue()
    {
        if (hud != null)
        {
            hud.ShowDialogue("Moi", "...");
        }
    }

    // Première réplique du dilemme
    public void OnExitDilemma()
    {
        if (DilemmaDone) return;

        DilemmaDone = true;

        if (hud != null)
        {
            hud.ShowDialogue("Moi", "Je peux pas les laisser pourrir ici...");
            hud.ShowObjective("Libérer les autres chiens");
            hud.UpdateCounter(freedDogs, totalDogsToFree);
        }
    }

    // Deuxième réplique après avoir appuyé sur E
    public void ShowRiskoussDialogue()
    {
        if (hud != null)
        {
            hud.ShowDialogue("Moi",
                "Ne vous inquiétez pas, Riksou à la Riskouss !!");
        }
    }

    // Joueur libère un autre chien
    public void OnPrisonerDogFreed(string dogLine)
    {
        freedDogs++;

        if (hud != null)
        {
            hud.UpdateCounter(freedDogs, totalDogsToFree);
            hud.ShowDialogue("Chien libéré", dogLine);

            if (freedDogs >= totalDogsToFree)
            {
                hud.ShowObjective(
                    "Tous les chiens sont libres, va les retrouver pour vous échapper");
            }
            if (phase3 != null) phase3.OnAllDogsFreed();
        }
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
