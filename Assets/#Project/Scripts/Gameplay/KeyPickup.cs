using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";
    private const KeyCode PICKUP_KEY = KeyCode.E;

    [SerializeField] private GameHUDController hud;
    [SerializeField] private InteractiveCage targetCage;
    [SerializeField] private string promptText = GameTexts.PROMPT_PICKUP_KEY;
    [SerializeField] private string pickupDialogue = GameTexts.DLG_KEY_PICKUP;

    private bool isPlayerNearby = false;

    void Update()
    {
        if (Time.timeScale == 0f || !isPlayerNearby) return;
        if (hud != null && hud.IsDialogueOpen()) return;

        if (hud != null)
        {
            hud.ShowPrompt(GameTexts.KEY_INTERACT, promptText);
        }

        if (Input.GetKeyDown(PICKUP_KEY))
        {
            if (targetCage != null)
            {
                targetCage.GiveKey();
            }

            if (hud != null)
            {
                hud.HidePrompt();
                bool cageAlreadySeen = targetCage != null && targetCage.HasBeenExaminedWithoutKey;
                bool isStartCageKey = targetCage != null && targetCage.IsPlayerStartCage;
                string contextualDialogue;

                if (isStartCageKey)
                {
                    contextualDialogue = cageAlreadySeen
                        ? GameTexts.DLG_START_CAGE_KEY_KNOWN
                        : GameTexts.DLG_START_CAGE_KEY_EARLY;
                }
                else
                {
                    contextualDialogue = cageAlreadySeen
                        ? GameTexts.DLG_KEY_PICKUP_KNOWN
                        : GameTexts.DLG_KEY_PICKUP_UNKNOWN;
                }

                hud.ShowDialogue(GameTexts.SPEAKER_PLAYER, contextualDialogue);
            }

            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PLAYER_TAG))
        {
            isPlayerNearby = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(PLAYER_TAG))
        {
            isPlayerNearby = false;
            if (hud != null)
            {
                hud.HidePrompt();
            }
        }
    }
}
