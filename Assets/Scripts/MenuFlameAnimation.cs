using UnityEngine;

public class MenuFlameAnimation : MonoBehaviour
{
    public float bobHeight = 0.2f;
    public float bobSpeed = 1.5f;

    public float swayAmount = 0.15f;
    public float swaySpeed = 0.8f;
    public Light flameLight;
    public float flickerAmount = 0.3f;
    public float flickerSpeed = 3f;

    private float baseIntensity;
    private Vector3 startPosition;

    void Start()
    {
        baseIntensity = flameLight.intensity;
        startPosition = transform.localPosition;
    }

    void Update()
    {
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobHeight;

        float sway = Mathf.Sin(Time.time * swaySpeed) * swayAmount;

        transform.localPosition = startPosition + new Vector3(sway, bob, 0);

        float flicker = Mathf.PerlinNoise(Time.time * flickerSpeed, 0);

        flameLight.intensity = baseIntensity + (flicker - 0.5f) * flickerAmount;
    }
}