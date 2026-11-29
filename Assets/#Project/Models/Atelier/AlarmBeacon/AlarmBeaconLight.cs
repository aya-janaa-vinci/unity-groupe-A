using UnityEngine;

// Fait clignoter/tourner le AlarmBeacon en Phase 3 (activer isAlarmActive = true)
public class AlarmBeaconLight : MonoBehaviour
{
    public bool isAlarmActive = false;
    public float spinSpeed = 320f;
    public float pulseSpeed = 6f;
    public float maxIntensity = 6f;

    private Transform reflector;
    private Light redLight;

    void Awake()
    {
        reflector = transform.Find("Reflector");
        redLight = GetComponentInChildren<Light>();
        if (redLight != null) redLight.enabled = isAlarmActive;
    }

    void Update()
    {
        if (redLight != null) redLight.enabled = isAlarmActive;
        if (!isAlarmActive) return;

        if (reflector != null)
            reflector.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);

        if (redLight != null)
            redLight.intensity = (0.35f + 0.65f * Mathf.Abs(Mathf.Sin(Time.time * pulseSpeed))) * maxIntensity;
    }
}
