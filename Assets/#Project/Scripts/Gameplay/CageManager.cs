using UnityEngine;
using UnityEngine.SceneManagement;

public class CageManager : MonoBehaviour
{
    private const string CREDITS_SCENE_NAME = "credits_scene";
    private const KeyCode DEBUG_CREDITS_KEY = KeyCode.C;

    [SerializeField] private GameHUDController hud;
    [SerializeField] private int totalDogsToFree = 3;
    [SerializeField] private bool enableDebugCreditsKey = true; // Mettre sur false avant la remise finale

    private int freedDogs = 0;

    void Start()
    {
        if (hud != null)
        {
            hud.ShowObjective("Trouver un moyen de sortir de la cage");
        }
    }

    void Update()
    {
        // Touche C temporaire pour tester l'ecran de credits depuis main_game
        if (enableDebugCreditsKey && Time.timeScale > 0f && Input.GetKeyDown(DEBUG_CREDITS_KEY))
        {
            LoadCredits();
        }
    }

    // Joueur casse le cadenas de sa propre cage 
    public void OnPlayerEscapedStartCage()
    {
        if (hud != null)
        {
            hud.ShowDialogue("Moi", "Enfin libre... Mais j'entends d'autres chiens qui pleurent. Je ne peux pas les laisser ici !");
            hud.ShowObjective("Libérer les autres chiens");
            hud.UpdateCounter(freedDogs, totalDogsToFree);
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
                hud.ShowObjective("Tous les chiens sont libres ! Place à la révolte !");
            }
        }
    }

    // Lance la scene de credits de fin (appelable a la fin du jeu ou via la touche debug C)
    public void LoadCredits()
    {
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        SceneManager.LoadScene(CREDITS_SCENE_NAME);
    }
}
