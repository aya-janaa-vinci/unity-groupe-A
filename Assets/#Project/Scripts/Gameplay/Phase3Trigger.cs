using UnityEngine;

// Zone de déclenchement d'une étape de la phase 3 (voir Phase3Director).
// Place-la sur un objet avec un Collider ; le joueur doit avoir le tag "Player".
[RequireComponent(typeof(Collider))]
public class Phase3Trigger : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";

    [SerializeField] private Phase3Director director;   // trouvé automatiquement si vide
    [SerializeField] private Phase3Director.Stage stage;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        if (director == null) director = FindFirstObjectByType<Phase3Director>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(PLAYER_TAG)) return;
        if (director == null || !director.CanTrigger(stage)) return;

        director.Trigger(stage);
    }
}
