using UnityEngine;

// Fait vaciller légèrement la lumière verte du panneau EXIT (ambiance horreur)
public class ExitSignFlicker : MonoBehaviour
{
    public float baseIntensity = 2.2f;
    public float flickerChance = 0.04f;

    private Light greenLight;

    void Awake() => greenLight = GetComponentInChildren<Light>();

    void Update()
    {
        if (greenLight == null) return;
        if (Random.value < flickerChance)
            greenLight.intensity = Random.Range(0.2f, baseIntensity * 0.6f);
        else
            greenLight.intensity = Mathf.Lerp(greenLight.intensity, baseIntensity, Time.deltaTime * 12f);
    }
}
