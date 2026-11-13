using UnityEngine;

[RequireComponent(typeof(Light))] //gameobj has a light component
public class CandleFlicker : MonoBehaviour
{
    public float minIntensity = 0.8f; //the min brightness of the candle
    public float maxIntensity = 1.2f; //the max brightness
    public float flickerSpeed = 3f; //speed of light flicker
    private Light candleLight; //stores a ref to the Point Light comp
    private float noiseOffset; //gices each candle a different flicker pattern

    void Start()
    {
        candleLight = GetComponent<Light>(); //finds the light comp attached to this gameobj
        noiseOffset = Random.Range(0f, 100f); //random offeset from 0 to 100, prevents candles from having the same flicker pattern
    }

    void Update()
    {
        float flicker = Mathf.PerlinNoise(Time.time * flickerSpeed, noiseOffset); //noise change as time passes, speed of flicker, and different pattern
        candleLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, flicker); //brightness value; 0 for min and 1 for max
    }
}
