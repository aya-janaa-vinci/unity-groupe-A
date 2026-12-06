using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DogController : MonoBehaviour
{
    private const string ANIMATION_SPEED = "Speed";
    private const string ANIMATION_BARK = "Bark";
    private const float MOVE_THRESHOLD = 0.1f;
    private const float ANIM_SPEED_WALK = 0.5f;
    private const float ANIM_SPEED_RUN = 1f;
    private const float ANIM_DAMP_TIME = 0.1f;

    // Constantes du correctif / debug pour monter les escaliers tout droit
    private const float STEP_LOWER_OFFSET = 0.05f;
    private const float STEP_LOWER_DISTANCE = 0.65f;
    private const float STEP_UPPER_DISTANCE = 0.75f;

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;

    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float runSpeed = 6.5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float stepHeight = 0.38f;
    [SerializeField] private float stepSmooth = 4.5f;

    [Header("Aboiement (F)")]
    [SerializeField] private AudioClip[] barkClips;
    [SerializeField] [Range(0f, 1f)] private float barkVolume = 0.85f;
    [SerializeField] private float barkCooldown = 0.45f;

    public bool canMove = true; // Pour situations où le chien ne peut pas bouger, commme en phase 1.

    private Rigidbody rb;
    private AudioSource barkAudioSource;
    private Vector3 moveDirection;
    private bool isRunning;
    private float nextBarkTime = 0f;
    private int lastBarkIndex = -1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        barkAudioSource = GetComponent<AudioSource>();
        if (barkAudioSource == null)
        {
            barkAudioSource = gameObject.AddComponent<AudioSource>();
            barkAudioSource.playOnAwake = false;
            barkAudioSource.spatialBlend = 0.65f;
            barkAudioSource.minDistance = 2f;
            barkAudioSource.maxDistance = 25f;
            barkAudioSource.bypassReverbZones = false;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (!canMove)
        {
            moveDirection = Vector3.zero;
            animator.SetFloat(ANIMATION_SPEED, 0f);
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;


        //compatible qwerty et azerty car prend la position physique sur le clavier
        if (Input.GetKey(KeyCode.D)) horizontal += 1f;
        if (Input.GetKey(KeyCode.A)) horizontal -= 1f;
        if (Input.GetKey(KeyCode.W)) vertical += 1f;
        if (Input.GetKey(KeyCode.S)) vertical -= 1f;

        isRunning = Input.GetKey(KeyCode.LeftShift); //on affecte a isRunning le resultat de l'appui sur la touche shift (appuye ? true : false)

        // On calcule la direction par rapport à où regarde la caméra
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        moveDirection = (camForward * vertical + camRight * horizontal).normalized;

        // Aboiement avec la touche F (animation + son)
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= nextBarkTime)
        {
            nextBarkTime = Time.time + barkCooldown;
            animator.SetTrigger(ANIMATION_BARK);
            PlayBarkSound();
        }

        // Envoi de la vitesse à l'Animator (0 = Idle, 0.5 = Walk, 1 = Run)
        float animSpeed = 0f;
        if (moveDirection.magnitude > MOVE_THRESHOLD)
        {
            if (isRunning)
            {
                animSpeed = ANIM_SPEED_RUN;
            }
            else
            {
                animSpeed = ANIM_SPEED_WALK;
            }
        }
        animator.SetFloat(ANIMATION_SPEED, animSpeed, ANIM_DAMP_TIME, Time.deltaTime);
    }

    void FixedUpdate()
    {
        //Determiner la vitesse (marche par defaut)
        float currentSpeed = walkSpeed;
        if (isRunning)
        {
            currentSpeed = runSpeed;
        }


        Vector3 velocity = moveDirection * currentSpeed;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        // Tourner le chien en douceur vers sa direction de marche
        if (moveDirection.magnitude > MOVE_THRESHOLD)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            Quaternion smoothRotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(smoothRotation);

            // Debug / correctif escaliers : aide le chien à franchir les marches tout droit
            HandleStairs();
        }
    }

    // Debug escaliers : la capsule horizontale du chien bloque contre les marches de face.
    // On teste avec 2 raycasts (bas et haut) : si un obstacle est devant les pattes mais que c'est libre au-dessus,
    // c'est une marche (pas un mur ni une cage) -> on soulève doucement le chien.
    private void HandleStairs()
    {
        int obstacleMask = ~(1 << gameObject.layer);
        Vector3 lowerOrigin = rb.position + Vector3.up * STEP_LOWER_OFFSET;
        Vector3 upperOrigin = rb.position + Vector3.up * stepHeight;

        bool lowerHit = Physics.Raycast(lowerOrigin, moveDirection, STEP_LOWER_DISTANCE, obstacleMask, QueryTriggerInteraction.Ignore);
        bool upperHit = Physics.Raycast(upperOrigin, moveDirection, STEP_UPPER_DISTANCE, obstacleMask, QueryTriggerInteraction.Ignore);

        if (lowerHit && !upperHit)
        {
            rb.position += Vector3.up * (stepSmooth * Time.fixedDeltaTime);
            if (rb.linearVelocity.y < 0f)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            }
        }
    }

    private void PlayBarkSound()
    {
        if (barkAudioSource == null || barkClips == null || barkClips.Length == 0) return;

        int index = Random.Range(0, barkClips.Length);
        if (barkClips.Length > 1 && index == lastBarkIndex)
        {
            index = (index + 1) % barkClips.Length;
        }

        lastBarkIndex = index;
        AudioClip clip = barkClips[index];
        if (clip == null) return;

        barkAudioSource.pitch = Random.Range(0.93f, 1.08f);
        barkAudioSource.PlayOneShot(clip, barkVolume);
    }
}