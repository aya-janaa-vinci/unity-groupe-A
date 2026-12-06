using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

// Phase 3 : la révolte.
// 1. Tous les chiens sont libérés  -> les chiens alliés apparaissent dans la cachette
// 2. Riksou arrive dans la cachette -> dialogue, alarme, dialogue, les chiens suivent Riksou
// 3. Bas des escaliers              -> caméras sur le garde et le directeur, dialogues, attaque, K.O.
// 4. Devant la porte de sortie      -> dialogue final, la porte s'ouvre
// 5. Après la porte                 -> victoire
// Les zones de déclenchement sont des objets avec le script Phase3Trigger.
public class Phase3Director : MonoBehaviour
{
    public enum Stage { Hideout, Stairs, ExitDoor, Exit, Outdoor, Credits }
    private enum Step { NotStarted, AllFreed, HideoutDone, ConfrontationDone, DoorOpened, OutdoorStarted, Escaped }
    [System.Serializable]
    public class AllyDog
    {
        public Transform dog;                    // modèle de chien NON jouable (pas le prefab PlayerDog)
        public string speakerName = "Chien";     // nom affiché quand il parle
        public float yOffset = 0f;               // à régler si le chien flotte ou s'enfonce dans le sol
        [HideInInspector] public Animator animator;
        [HideInInspector] public bool hasSpeed;
        [HideInInspector] public bool hasBark;
    }

    private const string ANIM_SPEED = "Speed";
    private const string ANIM_BARK = "Bark";
    private const float TRAIL_STEP = 0.35f;
    private const int TRAIL_MAX = 600;
    private const float CUTSCENE_CAMERA_DEPTH = 100f;

    // ---- Dialogues (modifie les textes ici) ----
    private const string RIKSOU = "Riksou";
    private const string LINE_HIDEOUT_1 = "La sortie est en bas des escaliers. Soyez prudents.";
    private const string LINE_HIDEOUT_2 = "VITE !! C'EST NOTRE SEULE CHANCE !";
    private const string GUARD = "Garde";
    private const string LINE_GUARD = "Vous pensiez vraiment vous en tirer comme ça ?";
    private const string DIRECTOR = "Directeur";
    private const string LINE_DIRECTOR = "J'ai encore plein d'expériences à tester. Vous allez rester avec moi un bon bout de temps !";
    private const string LINE_DOG_1 = "Je crois pas non.";
    private const string LINE_DOG_2 = "Dans tes rêves, le fou.";
    private const string LINE_DOG_3 = "...";
    private const string LINE_ATTACK = "À L'ATTAQUE !!!!";
    private const string LINE_EXIT = "Mes chers amis... place à la liberté.";
    private const string LINE_FREEDOM = "On est enfin... libres ?";

    [Header("Références (trouvées automatiquement si vides)")]
    [SerializeField] private GameHUDController hud;
    [SerializeField] private DogController player;

    [Header("Chiens alliés (désactivés au départ)")]
    [SerializeField] private List<AllyDog> allies = new List<AllyDog>();
    [SerializeField] private float followSpeed = 8f;
    [SerializeField] private int trailSpacing = 3;   // écart entre deux chiens qui suivent Riksou

    [Header("Caméras de cinématique (sans AudioListener, désactivées au départ)")]
    [SerializeField] private Camera camDogs;
    [SerializeField] private Camera camGuard;
    [SerializeField] private Camera camDirector;
    [SerializeField] private Camera camAttack;
    [SerializeField] private Camera camFreedom;
    [Header("Ennemis debout devant la porte")]
    [SerializeField] private Transform guard;
    [SerializeField] private Transform director;
    [SerializeField] private GameObject guardFlashlightBeam;
    [SerializeField] private MonoBehaviour[] enemyScriptsToDisable;   // patrouille, détection... pour qu'ils restent immobiles

    [Header("Placement des ennemis à l’alarme")]
    [SerializeField] private Transform guardDoorPoint;
    [SerializeField] private Transform directorDoorPoint;
    [SerializeField] private AudioSource directorSnoreAudio;
    private bool enemiesPlaced;

    [Header("Placements (objets vides, un par chien)")]
    [SerializeField] private Transform[] confrontationSlots;   // où les chiens se mettent avant l'attaque
    [SerializeField] private Transform[] exitSlots;            // où les chiens s'arrêtent devant la porte

    [Header("Alarme")]
    [SerializeField] private GameObject[] alarmObjects;   // prefab de la sirène (désactivé au départ)
    [SerializeField] private AudioSource alarmAudio;      // facultatif

    [Header("Son de chute des ennemis")]
    [SerializeField] private AudioClip fallSound;
    [SerializeField, Range(0f, 1f)] private float fallVolume = 1f;

    [Header("Sortie")]
    [SerializeField] private InteractiveDoor[] exitDoors;
    [SerializeField] private string victorySceneName = "";
    [SerializeField] private UnityEvent onEscaped;

    private Step step = Step.NotStarted;
    private bool alliesReady;
    private bool busy;
    private Camera activeCam;
    private int pounceCount;
    private int koCount;

    private readonly List<Vector3> trail = new List<Vector3>();
    private bool following;

    // ------------------------------------------------------------------ initialisation
    void Awake()
    {
        if (hud == null) hud = FindFirstObjectByType<GameHUDController>();

        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.GetComponent<DogController>();
            if (player == null) player = FindFirstObjectByType<DogController>();
        }
    }

    void Start()
    {
        foreach (GameObject g in alarmObjects)
        {
            if (g != null) g.SetActive(false);
        }
        foreach (Camera c in new[] { camDogs, camGuard, camDirector, camAttack, camFreedom })
        {
            if (c != null) c.gameObject.SetActive(false);
        }
        foreach (InteractiveDoor door in exitDoors)
        {
            if (door != null)
                door.SetLocked(true);
        }
    }

    // ------------------------------------------------------------------ appelé par CageManager
    public void OnAllDogsFreed()
    {
        if (step != Step.NotStarted) return;

        step = Step.AllFreed;
        StartCoroutine(AllFreedRoutine());
    }

    private IEnumerator AllFreedRoutine()
    {
        yield return new WaitForSeconds(1f);
        while (hud != null && hud.IsDialogueOpen()) yield return null;

        ActivateAllies();
        if (hud != null) hud.ShowObjective("Retrouver les autres chiens dans la cachette");
        alliesReady = true;
    }

    private void ActivateAllies()
    {
        foreach (AllyDog a in allies)
        {
            if (a.dog == null) continue;
            a.dog.gameObject.SetActive(true);
            a.animator = a.dog.GetComponentInChildren<Animator>(true);
            a.hasSpeed = HasParameter(a.animator, ANIM_SPEED);
            a.hasBark = HasParameter(a.animator, ANIM_BARK);
        }
    }

    // ------------------------------------------------------------------ appelé par Phase3Trigger
    public bool CanTrigger(Stage stage)
    {
        if (busy) return false;
        switch (stage)
        {
            case Stage.Hideout: return step == Step.AllFreed && alliesReady;
            case Stage.Stairs: return step == Step.HideoutDone;
            case Stage.ExitDoor: return step == Step.ConfrontationDone;
            case Stage.Outdoor: return step == Step.DoorOpened;
            case Stage.Credits: return step == Step.OutdoorStarted;
        }
        return false;
    }

    public void Trigger(Stage stage)
    {
        if (!CanTrigger(stage)) return;

        switch (stage)
        {
            case Stage.Hideout: StartCoroutine(HideoutRoutine()); break;
            case Stage.Stairs: StartCoroutine(ConfrontationRoutine()); break;
            case Stage.ExitDoor: StartCoroutine(ExitDoorRoutine()); break;
            case Stage.Outdoor: step = Step.OutdoorStarted; break;
            case Stage.Credits: StartCoroutine(EscapeRoutine()); break;
        }
    }

    // ------------------------------------------------------------------ étape 2 : la cachette et l'alarme
    private IEnumerator HideoutRoutine()
    {
        busy = true;
        Freeze(true);

        yield return StartCoroutine(Say(RIKSOU, LINE_HIDEOUT_1, null));

        foreach (GameObject g in alarmObjects)
        {
            if (g != null) g.SetActive(true);
        }
        if (alarmAudio != null) alarmAudio.Play();
        PlaceEnemiesAtDoor();
        yield return new WaitForSeconds(1.5f);

        yield return StartCoroutine(Say(RIKSOU, LINE_HIDEOUT_2, null));

        SwitchCamera(null);
        Freeze(false);
        StartFollowing();
        if (hud != null) hud.ShowObjective("Descendre les escaliers");

        step = Step.HideoutDone;
        busy = false;
    }

    private void PlaceEnemiesAtDoor()
    {
        if (enemiesPlaced) return;
        enemiesPlaced = true;

        if (directorSnoreAudio != null) directorSnoreAudio.Stop();
        if (guardFlashlightBeam != null) guardFlashlightBeam.SetActive(false);

        foreach (MonoBehaviour script in enemyScriptsToDisable)
        {
            if (script != null && script != this) script.enabled = false;
        }

        if (guard != null)
        {
            foreach (GuardPatrol patrol in guard.GetComponentsInChildren<GuardPatrol>(true))
                patrol.enabled = false;
        }

        PlaceEnemy(guard, guardDoorPoint);
        PlaceEnemy(director, directorDoorPoint);
    }

    private void PlaceEnemy(Transform enemy, Transform point)
    {
        if (enemy == null || point == null)
        {
            Debug.LogWarning("[Phase3] Ennemi ou point de sortie non renseigné.", this);
            return;
        }

        // La confrontation est statique : aucun agent ne doit reprendre le déplacement.
        foreach (NavMeshAgent agent in enemy.GetComponentsInChildren<NavMeshAgent>(true))
        {
            if (agent.enabled && agent.isOnNavMesh) agent.ResetPath();
            agent.enabled = false;
        }

        enemy.SetPositionAndRotation(point.position, point.rotation);
        foreach (Animator anim in enemy.GetComponentsInChildren<Animator>(true))
        {
            anim.applyRootMotion = false;
            if (HasParameter(anim, ANIM_SPEED)) anim.SetFloat(ANIM_SPEED, 0f);
        }
    }

    // ------------------------------------------------------------------ étape 3 : face au garde et au directeur
    private IEnumerator ConfrontationRoutine()
    {
        PlaceEnemiesAtDoor();
        busy = true;
        Freeze(true);
        StopFollowing();

        yield return StartCoroutine(MoveAlliesToSlots(confrontationSlots, 1.2f));

        yield return StartCoroutine(Say(GUARD, LINE_GUARD, camGuard));
        yield return StartCoroutine(Say(DIRECTOR, LINE_DIRECTOR, camDirector));
        yield return StartCoroutine(Say(AllyName(0), LINE_DOG_1, camDogs));
        yield return StartCoroutine(Say(AllyName(1), LINE_DOG_2, camDogs));
        yield return StartCoroutine(Say(AllyName(2), LINE_DOG_3, camDogs));
        yield return StartCoroutine(Say(RIKSOU, LINE_ATTACK, camDogs));

        SwitchCamera(camAttack);
        yield return StartCoroutine(AttackRoutine());

        SwitchCamera(null);
        Freeze(false);
        StartFollowing();
        if (hud != null) hud.ShowObjective("Rejoindre la porte de sortie");

        step = Step.ConfrontationDone;
        busy = false;
    }

    private IEnumerator AttackRoutine()
    {
        pounceCount = 0;
        for (int i = 0; i < allies.Count; i++)
        {
            Transform target = (i % 2 == 0) ? guard : director;
            if (allies[i].dog == null || target == null) continue;

            pounceCount++;
            StartCoroutine(Pounce(allies[i], target, i, i * 0.18f));
        }
        while (pounceCount > 0) yield return null;

        yield return new WaitForSeconds(0.3f);

        koCount = 0;
        if (guard != null) { koCount++; StartCoroutine(Knockout(guard)); }
        if (director != null) { koCount++; StartCoroutine(Knockout(director)); }
        while (koCount > 0) yield return null;

        yield return new WaitForSeconds(0.8f);

        // les chiens redescendent de leurs cibles
        foreach (AllyDog a in allies)
        {
            if (a.dog == null) continue;
            a.dog.SetParent(null, true);
            a.dog.rotation = Quaternion.Euler(0f, a.dog.eulerAngles.y, 0f);
            if (a.animator != null) a.animator.enabled = true;
        }
    }

    // Un chien court vers sa cible, saute dessus et reste sur elle
    private IEnumerator Pounce(AllyDog ally, Transform target, int index, float delay)
    {
        yield return new WaitForSeconds(delay);

        Transform d = ally.dog;
        Vector3 start = d.position;
        Vector3 toTarget = target.position - start;
        toTarget.y = 0f;
        Vector3 runEnd = target.position - toTarget.normalized * 2.2f;
        runEnd.y = start.y;

        SetSpeed(ally, 1f);
        float run = 0.9f;
        float t = 0f;
        while (t < run)
        {
            t += Time.deltaTime;
            d.position = Vector3.Lerp(start, runEnd, t / run);
            Face(d, target.position);
            yield return null;
        }

        if (ally.animator != null && ally.hasBark) ally.animator.SetTrigger(ANIM_BARK);

        Vector3 jumpStart = d.position;
        float side = ((index % 3) - 1) * 0.3f;
        Vector3 jumpEnd = target.position + Vector3.up * 1.0f + target.right * side;
        float jump = 0.55f;
        t = 0f;
        while (t < jump)
        {
            t += Time.deltaTime;
            float k = t / jump;
            Vector3 p = Vector3.Lerp(jumpStart, jumpEnd, k);
            p.y += Mathf.Sin(k * Mathf.PI) * 0.9f;
            d.position = p;
            Face(d, target.position);
            yield return null;
        }

        d.SetParent(target, true);
        SetSpeed(ally, 0f);
        pounceCount--;
    }

    // L'ennemi bascule en arrière, assommé
    private IEnumerator Knockout(Transform enemy)
    {
        NavMeshAgent agent = enemy.GetComponentInChildren<NavMeshAgent>();
        if (agent != null) agent.enabled = false;
        foreach (Animator anim in enemy.GetComponentsInChildren<Animator>())
        {
            if (IsAllyAnimator(anim)) continue;
            anim.enabled = false;
        }

        Quaternion from = enemy.rotation;
        Quaternion to = from * Quaternion.Euler(-90f, 0f, 0f);
        float duration = 0.9f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = t / duration;
            enemy.rotation = Quaternion.Slerp(from, to, k * k);
            yield return null;
        }
        enemy.rotation = to;

        if (fallSound != null)
        {
            AudioSource.PlayClipAtPoint(
                fallSound, enemy.position, fallVolume
            );
        }

        koCount--;
    }

    private bool IsAllyAnimator(Animator anim)
    {
        if (anim == null) return false;
        foreach (AllyDog a in allies)
        {
            if (a.animator == anim) return true;
            if (a.dog != null && anim.transform.IsChildOf(a.dog)) return true;
        }
        return false;
    }

    // ------------------------------------------------------------------ étape 4 : devant la porte

    private IEnumerator ExitDoorRoutine()
    {
        busy = true;
        Freeze(true);

        // Les chiens restent autour de Riksou.
        // On ne les déplace plus vers des Exit Slots.
        StopFollowing();

        yield return StartCoroutine(Say(RIKSOU, LINE_EXIT, null));

        foreach (InteractiveDoor door in exitDoors)
        {
            if (door != null)
            {
                door.SetLocked(false);
                door.Open();
            }
        }

        Freeze(false);
        StartFollowing();

        if (hud != null) hud.ShowObjective("Sortir !");

        step = Step.DoorOpened;
        busy = false;
    }


    // ------------------------------------------------------------------ étape 5 : la liberté
    private IEnumerator EscapeRoutine()
    {
        busy = true;
        Freeze(true);

        if (hud != null)
            hud.ShowObjective("Liberté !");

        // Laisser les chiens rejoindre Riksou avant la scène finale.
        float waitTime = 0f;
        while (waitTime < 3f)
        {
            waitTime += Time.deltaTime;
            yield return null;
        }

        StopFollowing();

        // Dernière caméra et dernier dialogue à l'extérieur.
        yield return StartCoroutine(Say(RIKSOU, LINE_FREEDOM, camFreedom));

        yield return new WaitForSeconds(1.5f);

        step = Step.Escaped;
        onEscaped.Invoke();

        if (!string.IsNullOrEmpty(victorySceneName))
        {
            SceneManager.LoadScene(victorySceneName);
        }

        busy = false;
    }

    // ------------------------------------------------------------------ outils
    private IEnumerator Say(string speaker, string text, Camera cam)
    {
        SwitchCamera(cam);
        if (hud == null) yield break;

        hud.ShowDialogue(speaker, text);
        yield return null;
        while (hud.IsDialogueOpen()) yield return null;
    }

    private void SwitchCamera(Camera cam)
    {
        if (activeCam != null) activeCam.gameObject.SetActive(false);
        activeCam = cam;
        if (cam != null)
        {
            cam.depth = CUTSCENE_CAMERA_DEPTH;
            cam.gameObject.SetActive(true);
        }
    }

    private void Freeze(bool freeze)
    {
        if (player != null) player.canMove = !freeze;
    }

    private string AllyName(int index)
    {
        if (index < allies.Count && allies[index] != null) return allies[index].speakerName;
        return "Chien";
    }

    private IEnumerator MoveAlliesToSlots(Transform[] slots, float duration)
    {
        if (slots == null || slots.Length == 0) yield break;

        List<Vector3> startPos = new List<Vector3>();
        List<Quaternion> startRot = new List<Quaternion>();
        foreach (AllyDog a in allies)
        {
            startPos.Add(a.dog != null ? a.dog.position : Vector3.zero);
            startRot.Add(a.dog != null ? a.dog.rotation : Quaternion.identity);
            SetSpeed(a, 1f);
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duration);
            for (int i = 0; i < allies.Count; i++)
            {
                if (allies[i].dog == null || slots[i % slots.Length] == null) continue;
                Transform slot = slots[i % slots.Length];
                allies[i].dog.position = Vector3.Lerp(startPos[i], slot.position, k);
                allies[i].dog.rotation = Quaternion.Slerp(startRot[i], slot.rotation, k);
            }
            yield return null;
        }

        foreach (AllyDog a in allies) SetSpeed(a, 0f);
    }

    private static void Face(Transform t, Vector3 point)
    {
        Vector3 dir = point - t.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f)
        {
            t.rotation = Quaternion.Slerp(t.rotation, Quaternion.LookRotation(dir), 12f * Time.deltaTime);
        }
    }

    private static void SetSpeed(AllyDog a, float value)
    {
        if (a.animator != null && a.hasSpeed) a.animator.SetFloat(ANIM_SPEED, value);
    }

    private static bool HasParameter(Animator animator, string parameterName)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;
        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.name == parameterName) return true;
        }
        return false;
    }

    // ------------------------------------------------------------------ les chiens suivent Riksou à la trace
    private void StartFollowing()
    {
        trail.Clear();
        if (player != null) trail.Add(player.transform.position);
        following = true;
    }

    private void StopFollowing()
    {
        following = false;
        foreach (AllyDog a in allies) SetSpeed(a, 0f);
    }

    void LateUpdate()
    {
        if (!following || player == null || trail.Count == 0) return;

        Vector3 p = player.transform.position;
        if ((p - trail[trail.Count - 1]).sqrMagnitude >= TRAIL_STEP * TRAIL_STEP)
        {
            trail.Add(p);
            if (trail.Count > TRAIL_MAX) trail.RemoveAt(0);
        }

        for (int i = 0; i < allies.Count; i++)
        {
            AllyDog a = allies[i];
            if (a.dog == null) continue;

            int index = trail.Count - 1 - (i + 1) * trailSpacing;
            Vector3 target = index >= 0 ? trail[index] : trail[0] - player.transform.forward * (i + 1) * 0.8f;
            target.y += a.yOffset;

            Vector3 current = a.dog.position;
            Vector3 next = Vector3.MoveTowards(current, target, followSpeed * Time.deltaTime);
            float speed = (next - current).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);

            Vector3 flat = next - current;
            flat.y = 0f;
            if (flat.sqrMagnitude > 0.00001f)
            {
                a.dog.rotation = Quaternion.Slerp(a.dog.rotation, Quaternion.LookRotation(flat), 10f * Time.deltaTime);
            }
            a.dog.position = next;

            if (a.animator != null && a.hasSpeed)
            {
                float anim = speed > 5f ? 1f : (speed > 0.8f ? 0.5f : 0f);
                a.animator.SetFloat(ANIM_SPEED, anim, 0.1f, Time.deltaTime);
            }
        }
    }

    // ------------------------------------------------------------------ tests rapides (clic droit sur le composant, en mode Play)
    [ContextMenu("Test 1 - Tous les chiens sont libérés")]
    private void Test1() { OnAllDogsFreed(); }

    [ContextMenu("Test 2 - Scène de la cachette")]
    private void Test2() { ActivateAllies(); step = Step.AllFreed; alliesReady = true; Trigger(Stage.Hideout); }

    [ContextMenu("Test 3 - Face au garde et au directeur")]
    private void Test3() { ActivateAllies(); step = Step.HideoutDone; Trigger(Stage.Stairs); }

    [ContextMenu("Test 4 - Porte de sortie")]
    private void Test4() { PlaceEnemiesAtDoor(); ActivateAllies(); step = Step.ConfrontationDone; Trigger(Stage.ExitDoor); }
}
