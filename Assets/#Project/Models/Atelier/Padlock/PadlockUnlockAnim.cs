using UnityEngine;

// Secoue le cadenas à chaque appui sur [E] en Phase 1, puis fait sauter l'anse à 100 %
public class PadlockUnlockAnim : MonoBehaviour
{
    public float shakeDuration = 0.12f;
    public float shakeIntensity = 12f;

    private Transform shackle;
    private Quaternion baseRot;
    private float shakeTimer;
    private bool unlocked;

    void Awake()
    {
        shackle = transform.Find("Shackle");
        baseRot = transform.localRotation;
    }

    public void TriggerShake()
    {
        if (!unlocked) shakeTimer = shakeDuration;
    }

    public void Unlock()
    {
        if (unlocked) return;
        unlocked = true;
        if (shackle != null)
            shackle.localPosition += new Vector3(0f, 0.035f, 0f);

        // Ajoute un Rigidbody pour que le cadenas tombe physiquement au sol !
        if (GetComponent<Rigidbody>() == null)
        {
            var rb = gameObject.AddComponent<Rigidbody>();
            rb.AddForce(transform.forward * 1.2f + Vector3.up * 0.8f, ForceMode.Impulse);
        }
    }

    void Update()
    {
        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            float angle = Mathf.Sin(Time.time * 80f) * shakeIntensity;
            transform.localRotation = baseRot * Quaternion.Euler(0f, 0f, angle);
        }
        else if (!unlocked)
        {
            transform.localRotation = Quaternion.Slerp(transform.localRotation, baseRot, Time.deltaTime * 15f);
        }
    }
}
