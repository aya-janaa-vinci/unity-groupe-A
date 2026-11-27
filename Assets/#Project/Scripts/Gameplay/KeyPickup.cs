using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";
    private const KeyCode PICKUP_KEY = KeyCode.E;
    private const string PICKUP_KEY_LABEL = "E";
    private const string PLAYER_SPEAKER = "Moi";

    [SerializeField] private GameHUDController hud;
    [SerializeField] private InteractiveCage targetCage;
    [SerializeField] private string promptText = "Ramasser la clé";
    [SerializeField] private string pickupDialogue = "Une clé rouillée ! Retournons à la porte.";

    private bool isPlayerNearby = false;

    void Update()
    {
        if (Time.timeScale == 0f || !isPlayerNearby) return;
        if (hud != null && hud.IsDialogueOpen()) return;

        if (hud != null)
        {
            hud.ShowPrompt(PICKUP_KEY_LABEL, promptText);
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
                hud.ShowDialogue(PLAYER_SPEAKER, pickupDialogue);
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
