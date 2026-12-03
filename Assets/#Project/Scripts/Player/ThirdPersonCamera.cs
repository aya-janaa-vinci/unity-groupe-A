using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    private const float WALL_OFFSET = 0.1f;

    [SerializeField] private Transform target; 
    [SerializeField] private float distance = 3.5f;
    [SerializeField] private float mouseSensitivity = 3f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 65f;
    [SerializeField] private float followSmooth = 15f;

    [SerializeField] private LayerMask collisionMask; 
    [SerializeField] private float collisionRadius = 0.2f;
    [SerializeField] private float minDistance = 0.6f;

    private float yaw;   // Rotation gauche / droite
    private float pitch = 15f; // Rotation haut / bas

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (target != null)
        {
            yaw = target.eulerAngles.y;
        }
    }

    void Update()
    {

        if(Time.timeScale == 0f) return;
        
        // Échap libère la souris, clic gauche la reverrouille
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch); // Empêche la caméra de faire un salto
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Calcul de la direction derrière le chien selon la souris
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 direction = rotation * Vector3.back;
        float finalDistance = distance;

        // Comme Physics.Raycast vu au cours, mais avec une petite sphère (anti-mur)
        if (Physics.SphereCast(target.position, collisionRadius, direction, out RaycastHit hit, distance, collisionMask))
        {
            finalDistance = Mathf.Clamp(hit.distance - WALL_OFFSET, minDistance, distance);
        }

        // Déplacement fluide de la caméra vers sa position finale
        Vector3 desiredPosition = target.position + direction * finalDistance;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSmooth * Time.deltaTime);
        transform.LookAt(target.position);
    }
}