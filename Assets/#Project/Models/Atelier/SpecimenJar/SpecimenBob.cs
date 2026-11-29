using UnityEngine;

// Fait flotter et tourner doucement le spécimen & les bulles dans SpecimenJar
public class SpecimenBob : MonoBehaviour
{
    public float bobHeight = 0.015f;
    public float bobSpeed = 1.6f;
    public float spinSpeed = 18f;

    private Transform core;
    private Vector3 startLocalPos;

    void Awake()
    {
        core = transform.Find("FloatingCore");
        if (core != null) startLocalPos = core.localPosition;
    }

    void Update()
    {
        if (core == null) return;
        float offsetY = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        core.localPosition = startLocalPos + new Vector3(0f, offsetY, 0f);
        core.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
    }
}
