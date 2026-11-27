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

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;

    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float runSpeed = 6.5f;
    [SerializeField] private float rotationSpeed = 10f;

    public bool canMove = true; // Pour situations où le chien ne peut pas bouger, commme en phase 1.

    private Rigidbody rb;
    private Vector3 moveDirection;
    private bool isRunning;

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
    }

    void Update()
    {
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

        // Aboiement avec la touche F
        if (Input.GetKeyDown(KeyCode.F))
        {
            animator.SetTrigger(ANIMATION_BARK);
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
        }
    }
}