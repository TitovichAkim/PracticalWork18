using UnityEngine;
using UnityEngine.Rendering.Universal;

public class HealthAndLight : MonoBehaviour
{
    public Health playerHealth;
    private Light2D _light;
    private void Awake ()
    {
        _light = GetComponent<Light2D>();
    }
    private void Update ()
    {
        _light.intensity = playerHealth.relativeHealth;
    }
}
