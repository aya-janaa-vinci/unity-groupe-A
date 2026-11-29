using UnityEngine;

// Fait tourner lentement (et de façon irrégulière/grippée) l'hélice de la VentGrate
public class VentFanSpinner : MonoBehaviour
{
    public float baseSpeed = 95f;
    public float stutterAmount = 40f;
    private Transform fanBlades;

    void Awake() => fanBlades = transform.Find("FanBlades");

    void Update()
    {
        if (fanBlades == null) return;
        float speed = baseSpeed + Mathf.Sin(Time.time * 3.2f) * stutterAmount;
        fanBlades.Rotate(0f, 0f, speed * Time.deltaTime, Space.Self);
    }
}
