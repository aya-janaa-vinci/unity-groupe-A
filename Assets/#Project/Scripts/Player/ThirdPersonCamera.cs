
using System.Collections;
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

    [Header("Duree de la cinematic")]
    [SerializeField] private float cameraMoveDuration = 2.5f;
    [SerializeField] private float cameraHoldDuration = 1.2f;

    private float yaw;
    private float pitch = 15f;

    private bool cinematicPlaying;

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
        if (Time.timeScale == 0f || cinematicPlaying) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetMouseButtonDown(0) &&
                 Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
    }

    void LateUpdate()
    {
        if (target == null || cinematicPlaying) return;

        GetNormalCameraPose(out Vector3 position, out Quaternion rotation);

        transform.position = Vector3.Lerp(
            transform.position,
            position,
            followSmooth * Time.deltaTime
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotation,
            followSmooth * Time.deltaTime
        );
    }

    private void GetNormalCameraPose(
        out Vector3 position,
        out Quaternion rotation)
    {
        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 direction = orbitRotation * Vector3.back;

        float finalDistance = distance;

        if (Physics.SphereCast(
            target.position,
            collisionRadius,
            direction,
            out RaycastHit hit,
            distance,
            collisionMask))
        {
            finalDistance = Mathf.Clamp(
                hit.distance - WALL_OFFSET,
                minDistance,
                distance
            );
        }

        position = target.position + direction * finalDistance;
        rotation = Quaternion.LookRotation(target.position - position);
    }

    // Cinematique du dilemme
    public IEnumerator PlayDilemmaCinematic(
    Transform exitCameraPosition,
    Transform exitLookTarget,
    Transform stairsCameraPosition,
    Transform stairsLookTarget)
    {
        if (target == null ||
            exitCameraPosition == null ||
            exitLookTarget == null ||
            stairsCameraPosition == null ||
            stairsLookTarget == null)
        {
            yield break;
        }

        cinematicPlaying = true;

        // 1. Premier regard : la porte de sortie
        Quaternion exitRotation = Quaternion.LookRotation(
            exitLookTarget.position - exitCameraPosition.position
        );

        yield return MoveCameraTo(
            exitCameraPosition.position,
            exitRotation
        );

        yield return new WaitForSeconds(cameraHoldDuration);

        // 2. Deuxieme regard : les escaliers
        Quaternion stairsRotation = Quaternion.LookRotation(
            stairsLookTarget.position - stairsCameraPosition.position
        );

        yield return MoveCameraTo(
            stairsCameraPosition.position,
            stairsRotation
        );

        yield return new WaitForSeconds(cameraHoldDuration);

        // 3. Troisieme regard : retour vers la porte
        yield return MoveCameraTo(
            exitCameraPosition.position,
            exitRotation
        );

        yield return new WaitForSeconds(cameraHoldDuration);

        // 4. Retour a la camera habituelle
        GetNormalCameraPose(
            out Vector3 normalPosition,
            out Quaternion normalRotation
        );

        yield return MoveCameraTo(
            normalPosition,
            normalRotation
        );

        cinematicPlaying = false;
    }

    private IEnumerator MoveCameraTo(
        Vector3 destination,
        Quaternion destinationRotation)
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        float elapsed = 0f;

        while (elapsed < cameraMoveDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / cameraMoveDuration
            );

            // Transition douce
            progress = Mathf.SmoothStep(0f, 1f, progress);

            transform.position = Vector3.Lerp(
                startPosition,
                destination,
                progress
            );

            transform.rotation = Quaternion.Slerp(
                startRotation,
                destinationRotation,
                progress
            );

            yield return null;
        }

        transform.position = destination;
        transform.rotation = destinationRotation;
    }
}
