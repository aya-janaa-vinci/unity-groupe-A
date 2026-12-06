using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameHUDController : MonoBehaviour
{
    private const KeyCode DIALOGUE_KEY = KeyCode.E;
    private const KeyCode OBJECTIVE_KEY = KeyCode.Tab;
    private const float DIALOGUE_INPUT_DELAY = 0.4f;
    private const float OBJECTIVE_FADE_DURATION = 0.8f;

    // Parametres de l'animation QTE "2. Anneau"
    private const int RING_SEGMENTS = 12;
    private const float RING_SIZE = 148f;
    private const float RING_RADIUS = 58f;
    private const float RING_STROKE_WIDTH = 8f;
    private const float RING_GAP_DEGREES = 4.6f;
    private const float HIGH_TENSION_RATIO = 0.82f;
    private const float SHAKE_START_RATIO = 0.65f;
    private const float PUNCH_DURATION = 0.09f;
    private const float SHOCKWAVE_DURATION = 0.22f;

    // Parametres du marqueur HUD vers la cachette
    private const float WAYPOINT_CANVAS_SIZE = 44f;
    private const float WAYPOINT_EDGE_MARGIN = 58f;
    private const float WAYPOINT_WORLD_Y_OFFSET = 1.35f;
    private const float WAYPOINT_FLOOR_THRESHOLD = 2.2f;

    [SerializeField] private float objectiveDisplayDuration = 5f;
    [SerializeField] private float lettersPerSecond = 40f;
    [SerializeField] private bool enableSpamSfx = true;
    [SerializeField] [Range(0f, 1f)] private float spamSfxVolume = 0.28f;

    private JournalController journal;
    private VisualElement objectiveBox;
    private Label objectiveLabel;

    private VisualElement counterBox;
    private Label counterLabel;

    private VisualElement hudRoot;
    private VisualElement waypointMarker;
    private VisualElement waypointCanvas;
    private Label waypointTitleLabel;
    private Label waypointDistanceLabel;

    // Etat du marqueur HUD vers la cachette
    private bool waypointActive;
    private Transform waypointTarget;
    private Transform playerTransform;
    private bool waypointOffscreen;
    private float waypointAngleRad;
    private float waypointPulsePhase;

    private VisualElement promptBox;
    private Label promptLabel;
    private VisualElement promptRingContainer;
    private VisualElement promptRingCanvas;
    private VisualElement promptShockwave;
    private VisualElement promptKeyCap;
    private Label promptKeyLabel;

    // Etat du QTE "2. Anneau"
    private bool isRingPromptActive;
    private float ringProgress01;
    private float lastRingProgress01;
    private bool breakSfxPlayed;
    private float punchTimer;
    private float shockwaveTimer;
    private AudioSource qteAudioSource;
    private AudioClip qteClickClip;
    private AudioClip qteBreakClip;

    private VisualElement dialogueBox;
    private Label speakerLabel;
    private Label dialogueLabel;
    private Label continueHint;

    // Timer pour cacher l'objectif après n secondes
    private float objectiveTimer;
    private bool hasObjective;
    private bool keepObjectiveVisible;
    private float objectiveOpacity = 0f;

    // État du texte lettre par lettre
    private bool isDialogueOpen;
    private string fullDialogueText = "";
    private float shownCharacters;
    private float dialogueLockTimer;

    public bool IsDialogueOpen()
    {
        return isDialogueOpen;
    }

    void OnEnable()
    {
        journal = GetComponent<JournalController>();

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        hudRoot = root.Q<VisualElement>("HudRoot") ?? root;

        objectiveBox = root.Q<VisualElement>("ObjectiveBox");
        objectiveLabel = root.Q<Label>("ObjectiveLabel");

        counterBox = root.Q<VisualElement>("CounterBox");
        counterLabel = root.Q<Label>("CounterLabel");

        waypointMarker = root.Q<VisualElement>("WaypointMarker");
        waypointCanvas = root.Q<VisualElement>("WaypointCanvas");
        waypointTitleLabel = root.Q<Label>("WaypointTitleLabel");
        waypointDistanceLabel = root.Q<Label>("WaypointDistanceLabel");

        if (waypointCanvas != null)
        {
            waypointCanvas.generateVisualContent -= OnGenerateWaypointVisualContent;
            waypointCanvas.generateVisualContent += OnGenerateWaypointVisualContent;
        }

        promptBox = root.Q<VisualElement>("PromptBox");
        promptLabel = root.Q<Label>("PromptLabel");
        promptRingContainer = root.Q<VisualElement>("PromptRingContainer");
        promptRingCanvas = root.Q<VisualElement>("PromptRingCanvas");
        promptShockwave = root.Q<VisualElement>("PromptShockwave");
        promptKeyCap = root.Q<VisualElement>("PromptKeyCap");
        promptKeyLabel = root.Q<Label>("PromptKeyLabel");

        if (promptRingCanvas != null)
        {
            promptRingCanvas.generateVisualContent -= OnGenerateRingVisualContent;
            promptRingCanvas.generateVisualContent += OnGenerateRingVisualContent;
        }

        InitQteAudio();

        dialogueBox = root.Q<VisualElement>("DialogueBox");
        speakerLabel = root.Q<Label>("SpeakerLabel");
        dialogueLabel = root.Q<Label>("DialogueLabel");
        continueHint = root.Q<Label>("ContinueHint");

        // Au démarrage, on cache les boîtes inutiles
        objectiveBox.style.display = DisplayStyle.None;
        counterBox.style.display = DisplayStyle.None;
        promptBox.style.display = DisplayStyle.None;
        dialogueBox.style.display = DisplayStyle.None;
        if (waypointMarker != null) waypointMarker.style.display = DisplayStyle.None;
    }

    void OnDisable()
    {
        if (promptRingCanvas != null)
        {
            promptRingCanvas.generateVisualContent -= OnGenerateRingVisualContent;
        }
        if (waypointCanvas != null)
        {
            waypointCanvas.generateVisualContent -= OnGenerateWaypointVisualContent;
        }
    }

    void OnDestroy()
    {
        if (qteClickClip != null) Destroy(qteClickClip);
        if (qteBreakClip != null) Destroy(qteBreakClip);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        
        
        // 1. Rappel manuel de l'objectif avec Tab
        if (hasObjective && Input.GetKeyDown(OBJECTIVE_KEY))
        {
            objectiveBox.style.display = DisplayStyle.Flex;
            objectiveOpacity = 1f;
            objectiveBox.style.opacity = objectiveOpacity;
            objectiveTimer = objectiveDisplayDuration;
        }

        // 2. Compte à rebours puis fondu progressif (fade-out), sauf en mode persistant (dès "Descendre les escaliers")
        if (!keepObjectiveVisible)
        {
            if (objectiveTimer > 0f)
            {
                objectiveTimer -= Time.deltaTime;
            }
            else if (objectiveOpacity > 0f)
            {
                objectiveOpacity -= Time.deltaTime / OBJECTIVE_FADE_DURATION;
                if (objectiveOpacity <= 0f)
                {
                    objectiveOpacity = 0f;
                    objectiveBox.style.display = DisplayStyle.None;
                }
                objectiveBox.style.opacity = objectiveOpacity;
            }
        }


        // 2b. Animation du QTE "2. Anneau" (punch touche, shockwave, micro-shake)
        UpdatePromptRingEffects();

        // 2c. Marqueur HUD vers la cachette des chiens
        UpdateHideoutWaypoint();

        // 3. Animation du dialogue 
        if (isDialogueOpen)
        {
            if (dialogueLockTimer > 0f)
            {
                dialogueLockTimer -= Time.deltaTime;
            }

            if (shownCharacters < fullDialogueText.Length)
            {
                shownCharacters += lettersPerSecond * Time.deltaTime;
                int count = Mathf.Min((int)shownCharacters, fullDialogueText.Length);
                dialogueLabel.text = fullDialogueText.Substring(0, count);

                // Appuyer sur E pendant l'écriture affiche tout le texte d'un coup (après délai anti-skip)
                if (dialogueLockTimer <= 0f && Input.GetKeyDown(DIALOGUE_KEY))
                {
                    shownCharacters = fullDialogueText.Length;
                    dialogueLabel.text = fullDialogueText;
                }
            }
            else
            {
                continueHint.style.visibility = Visibility.Visible;

                // Appuyer sur E quand le texte est fini ferme la boîte
                if (dialogueLockTimer <= 0f && Input.GetKeyDown(DIALOGUE_KEY))
                {
                    isDialogueOpen = false;
                    dialogueBox.style.display = DisplayStyle.None;
                }
            }
        }
    }

    public void ShowObjective(string objectiveText)
    {
        ShowObjective(objectiveText, false);
    }

    public void ShowObjective(string objectiveText, bool persistent)
    {
        if (journal != null)
        {
            journal.AddEntry(LogCategory.Info, GameTexts.SPEAKER_OBJECTIVE, objectiveText);
        }

        // A partir de "Descendre les escaliers", l'objectif reste affiche en continu pour toute la suite
        if (persistent ||
            (!string.IsNullOrEmpty(objectiveText) &&
             objectiveText.IndexOf("escalier", System.StringComparison.OrdinalIgnoreCase) >= 0))
        {
            keepObjectiveVisible = true;
        }

        // Gestion automatique du marqueur HUD vers la cachette des chiens
        UpdateWaypointTriggerFromObjective(objectiveText);

        hasObjective = true;
        objectiveLabel.text = objectiveText;
        objectiveOpacity = 1f;
        objectiveBox.style.opacity = objectiveOpacity;
        objectiveBox.style.display = DisplayStyle.Flex;
        objectiveTimer = objectiveDisplayDuration;
    }

    public void UpdateCounter(int freedCount, int totalCount)
    {
        counterBox.style.display = DisplayStyle.Flex;
        counterLabel.text = GameTexts.HUD_COUNTER_PREFIX + freedCount + GameTexts.HUD_COUNTER_SEPARATOR + totalCount;
    }

    // Version simple (sans anneau de progression)
    public void ShowPrompt(string keyName, string message)
    {
        promptBox.style.display = DisplayStyle.Flex;
        promptKeyLabel.text = keyName;
        promptLabel.text = message;

        isRingPromptActive = false;
        ringProgress01 = 0f;
        lastRingProgress01 = 0f;
        breakSfxPlayed = false;

        if (promptRingCanvas != null) promptRingCanvas.style.display = DisplayStyle.None;
        if (promptShockwave != null)
        {
            promptShockwave.style.display = DisplayStyle.None;
            promptShockwave.style.opacity = 0f;
        }
        if (promptRingContainer != null)
        {
            promptRingContainer.style.width = StyleKeyword.Auto;
            promptRingContainer.style.height = StyleKeyword.Auto;
            promptRingContainer.style.translate = new Translate(0f, 0f, 0f);
        }
        if (promptKeyLabel != null)
        {
            promptKeyLabel.style.fontSize = keyName.Length > 2 ? 15f : 20f;
        }
        if (promptKeyCap != null)
        {
            promptKeyCap.style.height = 44f;
            promptKeyCap.style.scale = new Scale(Vector3.one);
        }
    }

    // Version QTE "2. Anneau" (12 segments + punch + shockwave + micro-shake)
    public void ShowPrompt(string keyName, string message, float progress01)
    {
        float clamped = Mathf.Clamp01(progress01);

        promptBox.style.display = DisplayStyle.Flex;
        promptKeyLabel.text = keyName;
        promptLabel.text = message;

        if (!isRingPromptActive)
        {
            isRingPromptActive = true;
            lastRingProgress01 = clamped;
            breakSfxPlayed = false;
            punchTimer = 0f;
            shockwaveTimer = 0f;

            if (promptRingContainer != null)
            {
                promptRingContainer.style.width = RING_SIZE;
                promptRingContainer.style.height = RING_SIZE;
            }
            if (promptRingCanvas != null) promptRingCanvas.style.display = DisplayStyle.Flex;
            if (promptShockwave != null)
            {
                promptShockwave.style.display = DisplayStyle.Flex;
                promptShockwave.style.opacity = 0f;
            }
            if (promptKeyLabel != null)
            {
                promptKeyLabel.style.fontSize = keyName.Length > 2 ? 14f : 20f;
            }
            if (promptKeyCap != null)
            {
                promptKeyCap.style.height = keyName.Length > 2 ? 36f : 44f;
            }
        }

        // Detecte chaque coup de spam (hausse de progression)
        if (clamped > lastRingProgress01 + 0.005f)
        {
            TriggerRingPunch(clamped);
        }

        if (clamped >= 0.999f && !breakSfxPlayed)
        {
            breakSfxPlayed = true;
            PlayQteBreakSfx();
        }
        else if (clamped < 0.1f)
        {
            breakSfxPlayed = false;
        }

        ringProgress01 = clamped;
        lastRingProgress01 = clamped;

        if (promptRingCanvas != null)
        {
            promptRingCanvas.MarkDirtyRepaint();
        }
    }

    public void HidePrompt()
    {
        promptBox.style.display = DisplayStyle.None;
        isRingPromptActive = false;
        ringProgress01 = 0f;
        lastRingProgress01 = 0f;
        breakSfxPlayed = false;
        punchTimer = 0f;
        shockwaveTimer = 0f;

        if (promptRingContainer != null)
        {
            promptRingContainer.style.translate = new Translate(0f, 0f, 0f);
        }
        if (promptKeyCap != null)
        {
            promptKeyCap.style.scale = new Scale(Vector3.one);
        }
        if (promptShockwave != null)
        {
            promptShockwave.style.opacity = 0f;
        }
    }

    private void TriggerRingPunch(float ratio)
    {
        punchTimer = PUNCH_DURATION;
        shockwaveTimer = SHOCKWAVE_DURATION;
        if (ratio < 0.999f)
        {
            PlayQteClickSfx(ratio);
        }
    }

    private void UpdatePromptRingEffects()
    {
        if (!isRingPromptActive) return;

        // 1. Punch de la touche verre (scale 1.22 -> 1.0 + flash bordure blanche)
        if (promptKeyCap != null)
        {
            if (punchTimer > 0f)
            {
                punchTimer = Mathf.Max(0f, punchTimer - Time.deltaTime);
                float t = punchTimer / PUNCH_DURATION; // 1 -> 0
                float s = Mathf.Lerp(1f, 1.22f, t);
                promptKeyCap.style.scale = new Scale(new Vector3(s, s, 1f));
                Color borderFlash = Color.Lerp(new Color(1f, 1f, 1f, 0.72f), Color.white, t);
                promptKeyCap.style.borderTopColor = borderFlash;
                promptKeyCap.style.borderBottomColor = borderFlash;
                promptKeyCap.style.borderLeftColor = borderFlash;
                promptKeyCap.style.borderRightColor = borderFlash;
                promptKeyCap.style.backgroundColor = Color.Lerp(
                    new Color(22f / 255f, 26f / 255f, 34f / 255f, 0.56f),
                    new Color(1f, 1f, 1f, 0.32f),
                    t
                );
            }
            else
            {
                promptKeyCap.style.scale = new Scale(Vector3.one);
                promptKeyCap.style.borderTopColor = new Color(1f, 1f, 1f, 0.85f);
                promptKeyCap.style.borderLeftColor = new Color(1f, 1f, 1f, 0.62f);
                promptKeyCap.style.borderRightColor = new Color(1f, 1f, 1f, 0.35f);
                promptKeyCap.style.borderBottomColor = new Color(1f, 1f, 1f, 0.45f);
                promptKeyCap.style.backgroundColor = new Color(22f / 255f, 26f / 255f, 34f / 255f, 0.56f);
            }
        }

        // 2. Onde de choc (shockwave) a chaque coup : scale 0.95 -> 1.95, opacity 0.9 -> 0
        if (promptShockwave != null)
        {
            if (shockwaveTimer > 0f)
            {
                shockwaveTimer = Mathf.Max(0f, shockwaveTimer - Time.deltaTime);
                float u = 1f - (shockwaveTimer / SHOCKWAVE_DURATION); // 0 -> 1
                float eased = 1f - (1f - u) * (1f - u);
                float s = Mathf.Lerp(0.95f, 1.95f, eased);
                promptShockwave.style.scale = new Scale(new Vector3(s, s, 1f));
                promptShockwave.style.opacity = Mathf.Lerp(0.9f, 0f, eased);
            }
            else
            {
                promptShockwave.style.opacity = 0f;
            }
        }

        // 3. Micro-shake intense quand la jauge depasse 65 %
        if (promptRingContainer != null)
        {
            if (ringProgress01 >= SHAKE_START_RATIO && ringProgress01 < 0.999f)
            {
                float intensity = Mathf.Lerp(1.6f, 2.8f, (ringProgress01 - SHAKE_START_RATIO) / (1f - SHAKE_START_RATIO));
                float sx = Mathf.Sin(Time.time * 68f) * intensity;
                float sy = Mathf.Cos(Time.time * 83f) * (intensity * 0.7f);
                promptRingContainer.style.translate = new Translate(sx, sy, 0f);
            }
            else
            {
                promptRingContainer.style.translate = new Translate(0f, 0f, 0f);
            }
        }
    }

    private void OnGenerateRingVisualContent(MeshGenerationContext mgc)
    {
        if (!isRingPromptActive) return;

        Painter2D painter = mgc.painter2D;
        Vector2 center = new Vector2(RING_SIZE * 0.5f, RING_SIZE * 0.5f);
        float segSpan = 360f / RING_SEGMENTS;
        float halfGap = RING_GAP_DEGREES * 0.5f;

        int litCount = Mathf.FloorToInt(ringProgress01 * RING_SEGMENTS + 0.001f);
        bool highTension = ringProgress01 >= HIGH_TENSION_RATIO;

        Color unlitColor = new Color(1f, 1f, 1f, 0.16f);
        Color litColor = highTension
            ? new Color(245f / 255f, 239f / 255f, 224f / 255f, 1f)   // #F5EFE0 blanc os
            : new Color(230f / 255f, 82f / 255f, 73f / 255f, 1f);    // #E65249 rouge vif
        Color glowColor = highTension
            ? new Color(1f, 1f, 1f, 0.32f)
            : new Color(230f / 255f, 82f / 255f, 73f / 255f, 0.30f);

        painter.lineCap = LineCap.Butt;

        for (int i = 0; i < RING_SEGMENTS; i++)
        {
            float startDeg = -90f + i * segSpan + halfGap;
            float endDeg = -90f + (i + 1) * segSpan - halfGap;
            bool isLit = i < litCount;

            if (isLit)
            {
                // Halo lumineux doux derriere le segment
                painter.lineWidth = RING_STROKE_WIDTH + 6f;
                painter.strokeColor = glowColor;
                painter.BeginPath();
                painter.Arc(center, RING_RADIUS, Angle.Degrees(startDeg), Angle.Degrees(endDeg));
                painter.Stroke();
            }

            painter.lineWidth = RING_STROKE_WIDTH;
            painter.strokeColor = isLit ? litColor : unlitColor;
            painter.BeginPath();
            painter.Arc(center, RING_RADIUS, Angle.Degrees(startDeg), Angle.Degrees(endDeg));
            painter.Stroke();
        }
    }

    private void InitQteAudio()
    {
        if (qteAudioSource == null)
        {
            qteAudioSource = gameObject.AddComponent<AudioSource>();
            qteAudioSource.playOnAwake = false;
            qteAudioSource.spatialBlend = 0f;
            qteAudioSource.bypassReverbZones = true;
        }
        if (qteClickClip == null) qteClickClip = BuildClickClip();
        if (qteBreakClip == null) qteBreakClip = BuildBreakClip();
    }

    private void PlayQteClickSfx(float ratio)
    {
        if (!enableSpamSfx || qteAudioSource == null || qteClickClip == null) return;
        qteAudioSource.pitch = Mathf.Lerp(0.85f, 1.95f, ratio);
        qteAudioSource.PlayOneShot(qteClickClip, spamSfxVolume * 0.75f);
    }

    private void PlayQteBreakSfx()
    {
        if (!enableSpamSfx || qteAudioSource == null || qteBreakClip == null) return;
        qteAudioSource.pitch = 1f;
        qteAudioSource.PlayOneShot(qteBreakClip, spamSfxVolume);
    }

    private static AudioClip BuildClickClip()
    {
        const int sr = 44100;
        const float dur = 0.055f;
        int samples = Mathf.CeilToInt(sr * dur);
        float[] data = new float[samples];
        float phase = 0f;
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float freq = Mathf.Lerp(260f, 95f, t);
            phase += freq / sr;
            float tri = 2f * Mathf.Abs(2f * (phase - Mathf.Floor(phase + 0.5f))) - 1f;
            float env = Mathf.Pow(1f - t, 2.2f);
            data[i] = tri * env * 0.65f;
        }
        var clip = AudioClip.Create("QTE_Click", samples, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip BuildBreakClip()
    {
        const int sr = 44100;
        const float dur = 0.24f;
        int samples = Mathf.CeilToInt(sr * dur);
        float[] data = new float[samples];
        float[] freqs = { 520f, 780f };
        for (int n = 0; n < freqs.Length; n++)
        {
            int startIdx = Mathf.FloorToInt(n * 0.055f * sr);
            int noteLen = Mathf.FloorToInt(0.16f * sr);
            float phase = 0f;
            for (int j = 0; j < noteLen && (startIdx + j) < samples; j++)
            {
                float t = (float)j / noteLen;
                float f = Mathf.Lerp(freqs[n], freqs[n] * 1.32f, t);
                phase += 2f * Mathf.PI * f / sr;
                float env = Mathf.Sin(Mathf.Min(1f, t * 14f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - t, 2f);
                data[startIdx + j] += Mathf.Sin(phase) * env * 0.45f;
            }
        }
        var clip = AudioClip.Create("QTE_Break", samples, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    public void ShowDialogue(string speaker, string message)
    {
        if(journal != null)
        {
            journal.AddEntry(LogCategory.Dialogue, speaker, message);
        }

        isDialogueOpen = true;
        fullDialogueText = message;
        shownCharacters = 0f;
        dialogueLockTimer = DIALOGUE_INPUT_DELAY;

        speakerLabel.text = speaker;
        dialogueLabel.text = "";
        continueHint.style.visibility = Visibility.Hidden;
        dialogueBox.style.display = DisplayStyle.Flex;
    }

    // --- Marqueur HUD directionnel vers la cachette des chiens ---
    public void SetHideoutWaypointActive(bool active)
    {
        waypointActive = active;
        if (active)
        {
            ResolveWaypointTargets();
        }
        else if (waypointMarker != null)
        {
            waypointMarker.style.display = DisplayStyle.None;
        }
    }

    private void UpdateWaypointTriggerFromObjective(string objectiveText)
    {
        if (string.IsNullOrEmpty(objectiveText)) return;

        bool isHideoutObjective =
            objectiveText.IndexOf("cachette", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectiveText.IndexOf("retrouver", System.StringComparison.OrdinalIgnoreCase) >= 0;

        bool isPostHideoutObjective =
            objectiveText.IndexOf("escalier", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectiveText.IndexOf("porte de sortie", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectiveText.IndexOf("sortir", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectiveText.IndexOf("libert", System.StringComparison.OrdinalIgnoreCase) >= 0;

        if (isHideoutObjective)
        {
            SetHideoutWaypointActive(true);
        }
        else if (isPostHideoutObjective)
        {
            SetHideoutWaypointActive(false);
        }
    }

    private void ResolveWaypointTargets()
    {
        if (waypointTarget == null)
        {
            GameObject triggerGo = GameObject.Find("Trigger_Hideout");
            if (triggerGo != null)
            {
                waypointTarget = triggerGo.transform;
            }
            else
            {
                GameObject rallyGo = GameObject.Find("Dogs_RallyPoint1");
                if (rallyGo != null) waypointTarget = rallyGo.transform;
            }
        }

        if (playerTransform == null)
        {
            var dog = FindAnyObjectByType<DogController>();
            if (dog != null) playerTransform = dog.transform;
        }
    }

    private void UpdateHideoutWaypoint()
    {
        if (waypointMarker == null) return;

        if (!waypointActive || isDialogueOpen)
        {
            waypointMarker.style.display = DisplayStyle.None;
            return;
        }

        if (waypointTarget == null) ResolveWaypointTargets();
        Camera cam = Camera.main;
        if (waypointTarget == null || cam == null || hudRoot == null)
        {
            waypointMarker.style.display = DisplayStyle.None;
            return;
        }

        float panelW = hudRoot.resolvedStyle.width;
        float panelH = hudRoot.resolvedStyle.height;
        if (float.IsNaN(panelW) || float.IsNaN(panelH) || panelW < 10f || panelH < 10f)
        {
            return;
        }

        Vector3 targetWorld = waypointTarget.position + Vector3.up * WAYPOINT_WORLD_Y_OFFSET;
        Vector3 refPos = playerTransform != null ? playerTransform.position : cam.transform.position;
        float distMeters = Vector3.Distance(refPos, waypointTarget.position);

        if (distMeters < 1.8f)
        {
            waypointMarker.style.display = DisplayStyle.None;
            return;
        }

        Vector3 local = cam.transform.InverseTransformPoint(targetWorld);
        float px;
        float py;
        bool isOffscreen = false;

        if (local.z > 0.05f)
        {
            Vector3 vp = cam.WorldToViewportPoint(targetWorld);
            px = vp.x * panelW;
            py = (1f - vp.y) * panelH;

            if (px < WAYPOINT_EDGE_MARGIN || px > panelW - WAYPOINT_EDGE_MARGIN ||
                py < WAYPOINT_EDGE_MARGIN || py > panelH - WAYPOINT_EDGE_MARGIN)
            {
                isOffscreen = true;
            }
        }
        else
        {
            isOffscreen = true;
            px = panelW * 0.5f;
            py = panelH * 0.5f;
        }

        if (isOffscreen)
        {
            Vector2 dir = new Vector2(local.x, -local.y);
            if (dir.sqrMagnitude < 0.0001f) dir = Vector2.down;
            dir.Normalize();

            float halfW = Mathf.Max(10f, panelW * 0.5f - WAYPOINT_EDGE_MARGIN);
            float halfH = Mathf.Max(10f, panelH * 0.5f - WAYPOINT_EDGE_MARGIN);
            float tx = Mathf.Abs(dir.x) > 0.0001f ? halfW / Mathf.Abs(dir.x) : float.MaxValue;
            float ty = Mathf.Abs(dir.y) > 0.0001f ? halfH / Mathf.Abs(dir.y) : float.MaxValue;
            float tEdge = Mathf.Min(tx, ty);

            px = panelW * 0.5f + dir.x * tEdge;
            py = panelH * 0.5f + dir.y * tEdge;
            waypointAngleRad = Mathf.Atan2(dir.y, dir.x);
        }

        waypointOffscreen = isOffscreen;
        waypointPulsePhase += Time.deltaTime * 3.4f;

        waypointMarker.style.display = DisplayStyle.Flex;
        waypointMarker.style.left = px;
        waypointMarker.style.top = py;

        if (waypointTitleLabel != null)
        {
            waypointTitleLabel.text = "CACHETTE";
        }
        if (waypointDistanceLabel != null)
        {
            float deltaY = waypointTarget.position.y - refPos.y;
            string floorHint = deltaY > WAYPOINT_FLOOR_THRESHOLD ? " ▲" : (deltaY < -WAYPOINT_FLOOR_THRESHOLD ? " ▼" : "");
            waypointDistanceLabel.text = $"{Mathf.RoundToInt(distMeters)} m{floorHint}";
        }

        if (waypointCanvas != null)
        {
            waypointCanvas.MarkDirtyRepaint();
        }
    }

    private void OnGenerateWaypointVisualContent(MeshGenerationContext mgc)
    {
        if (!waypointActive) return;

        Painter2D painter = mgc.painter2D;
        Vector2 c = new Vector2(WAYPOINT_CANVAS_SIZE * 0.5f, WAYPOINT_CANVAS_SIZE * 0.5f);
        float pulse = 0.5f + 0.5f * Mathf.Sin(waypointPulsePhase);

        Color crimson = new Color(230f / 255f, 82f / 255f, 73f / 255f, 1f);
        Color bone = new Color(245f / 255f, 239f / 255f, 224f / 255f, 0.95f);

        // 1. Onde pulsante douce autour du marqueur
        float ringRadius = Mathf.Lerp(11f, 19.5f, pulse);
        float ringAlpha = Mathf.Lerp(0.55f, 0.08f, pulse);
        painter.lineWidth = 2f;
        painter.strokeColor = new Color(crimson.r, crimson.g, crimson.b, ringAlpha);
        painter.BeginPath();
        painter.Arc(c, ringRadius, Angle.Degrees(0f), Angle.Degrees(360f));
        painter.Stroke();

        if (waypointOffscreen)
        {
            // 2a. Hors champ : fleche directionnelle rotative pointant vers la cachette
            Vector2 fwd = new Vector2(Mathf.Cos(waypointAngleRad), Mathf.Sin(waypointAngleRad));
            Vector2 right = new Vector2(-fwd.y, fwd.x);

            Vector2 tip = c + fwd * 14f;
            Vector2 leftWing = c - fwd * 7f - right * 9f;
            Vector2 notch = c - fwd * 3f;
            Vector2 rightWing = c - fwd * 7f + right * 9f;

            painter.fillColor = crimson;
            painter.BeginPath();
            painter.MoveTo(tip);
            painter.LineTo(leftWing);
            painter.LineTo(notch);
            painter.LineTo(rightWing);
            painter.ClosePath();
            painter.Fill();

            painter.lineWidth = 1.6f;
            painter.strokeColor = bone;
            painter.Stroke();
        }
        else
        {
            // 2b. A l'ecran : losange horreur cramoisi + contour os
            float r = 9.5f;
            painter.fillColor = crimson;
            painter.BeginPath();
            painter.MoveTo(c + new Vector2(0f, -r));
            painter.LineTo(c + new Vector2(r, 0f));
            painter.LineTo(c + new Vector2(0f, r));
            painter.LineTo(c + new Vector2(-r, 0f));
            painter.ClosePath();
            painter.Fill();

            painter.lineWidth = 1.8f;
            painter.strokeColor = bone;
            painter.Stroke();

            // Petit point central blanc os
            painter.fillColor = bone;
            painter.BeginPath();
            painter.Arc(c, 2.5f, Angle.Degrees(0f), Angle.Degrees(360f));
            painter.Fill();
        }
    }
}
