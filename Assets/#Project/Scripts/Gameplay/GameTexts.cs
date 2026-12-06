/// <summary>
/// Source unique de toutes les chaines de texte affichees dans le HUD,
/// les objectifs, les prompts et les dialogues.
/// Toutes les valeurs sont en const string
/// </summary>
public static class GameTexts
{
    // --- Noms des intervenants ---
    public const string SPEAKER_PLAYER = "Moi";
    public const string SPEAKER_FREED_DOG = "Chien libéré";
    public const string SPEAKER_OBJECTIVE = "Objectif";

    // --- Touches affichees dans les prompts ---
    public const string KEY_INTERACT = "E";
    public const string KEY_SPACE = "SPACE";

    // --- HUD & Journal ---
    public const string HUD_COUNTER_PREFIX = "Chiens libérés : ";
    public const string HUD_COUNTER_SEPARATOR = " / ";
    public const string JOURNAL_EMPTY = "Aucune entrée enregistrée.";

    // --- Objectifs ---
    public const string OBJ_ESCAPE_START_CAGE = "Trouver un moyen de sortir de la cage";
    public const string OBJ_FIND_EXIT = "Trouver la sortie";
    public const string OBJ_FREE_OTHER_DOGS = "Libérer les autres chiens";
    public const string OBJ_ALL_DOGS_FREED = "Tous les chiens sont libres ! Place à la révolte !";

    // --- Dialogues histoire ---
    public const string DLG_ESCAPED_START_CAGE = "Vite, je dois trouver la sortie !";
    public const string DLG_HESITATION = "...";
    public const string DLG_EXIT_DILEMMA = "Je peux pas les laisser pourrir ici... c'est mes freros de croquette !";
    public const string DLG_RIKSOU_RESCUE = "Ne vous inquiétez pas, Riksou à la Riskouss !!";
    public const string DLG_EXIT_STILL_DOGS_LEFT = "Il reste encore des freros à libérer... je pars pas sans eux !";

    // --- Dialogues par defaut (cages, cles, portes, inspection) ---
    public const string DLG_CAGE_NEEDS_KEY_1 = "Hmm, on dirait qu'il faut une clé spéciale pour ouvrir cette cage.";
    public const string DLG_CAGE_NEEDS_KEY_2 = "Où peut-elle bien être ?!";
    public const string DLG_CAGE_STILL_NEEDS_KEY = "Toujours verrouillée... il me faut vraiment cette clé spéciale.";
    public const string DLG_START_CAGE_STILL_NEEDS_KEY = "Toujours fermée...";
    public const string DLG_PRISONER_DEFAULT = "Merci ! Occupe-toi de libérer un autre chien !";
    public const string DLG_KEY_PICKUP = "Une clé !";
    public const string DLG_START_CAGE_KEY_EARLY = "Mmh, une clé..";
    public const string DLG_START_CAGE_KEY_KNOWN = "Une clé ! Peut-être qu'elle fonctionnera sur ma cage..";
    public const string DLG_KEY_PICKUP_UNKNOWN = "Une clé spéciale ! Mmh, intéressant";
    public const string DLG_KEY_PICKUP_KNOWN = "La clé spéciale ! Retournons libérer le grand chien dans sa cage !";
    public const string DLG_DOOR_REQUIRES_DOGS = "Je peux pas passer par là tant que tous les freros ne sont pas libres !";
    public const string DLG_INSPECT_DEFAULT = "Ew...";

    // --- Sequence d'inspection des gardes morts (ordre libre) ---
    public const string DLG_CORPSE_FIRST = "Ew... c'est quoi ça ?! J'ai un très mauvais pressentiment.";
    public const string DLG_CORPSE_SECOND = "Encore un ?! Ok, quoi que ce soit qui traîne à cet étage, je veux PAS le croiser...";
    public const string DLG_CORPSE_REPEAT = "Toujours aussi mort...";

    // --- Prompts d'interaction ---
    public const string PROMPT_EXAMINE_LOCK = "Examiner le cadenas";
    public const string PROMPT_FORCE_LOCK = "Forcer le cadenas";
    public const string PROMPT_FREE_DOG = "Libérer le chien";
    public const string PROMPT_UNLOCK_WITH_KEY = "Déverrouiller avec la clé";
    public const string PROMPT_OPEN_DOOR = "Ouvrir la porte";
    public const string PROMPT_CLOSE_DOOR = "Fermer la porte";
    public const string PROMPT_DOOR_LOCKED = "Porte verrouillée";
    public const string PROMPT_PICKUP_KEY = "Ramasser la clé";
    public const string PROMPT_INSPECT = "Inspecter";

    // --- Variantes aleatoires quand on libere un chien (tirees sans doublon) ---
    public static readonly string[] FREED_DOG_LINES =
    {
        "La rentrée c'est dur, la sortie c'est sûr !",
        "Enfin libre ! Merci fréro, on se retrouve dehors !",
        "Deux semaines aux croquettes premier prix... j'en pouvais plus !",
        "Wouf ! Merci chef, libère les autres qu'on se tire d'ici !",
        "J'ai cru que j'allais finir en cobaye... t'es le GOAT Riksou !",
        "C'est bon, j'ai ma dose de fourrière. À tout de suite dehors !"
    };

    // --- Variantes dediees au TOUT DERNIER chien libere ---
    public static readonly string[] LAST_DOG_FREED_LINES =
    {
        "On est tous libres ! Allez Riksou, c'est l'heure de la révolte !",
        "J'étais le dernier ! Tous vers la sortie, c'est parti !",
        "La rentrée c'est dur, la sortie c'est sûr ! On est au complet, on fonce !"
    };
}
