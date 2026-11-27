using UnityEngine;

public class CageManager : MonoBehaviour
{
    [SerializeField] private GameHUDController hud;
    [SerializeField] private int totalDogsToFree = 3;

    private int freedDogs = 0;

    void Start()
    {
        if (hud != null)
        {
            hud.ShowObjective("Trouver un moyen de sortir de la cage");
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
}
