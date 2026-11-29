using GDS.Core.Events;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class Brightness : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Volume postProcessVolume;
    [SerializeField] private Slider exposureSlider;

    private ColorAdjustments colorAdjustments;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Retrieve the ColorAdjustments override from the volume profile
        if (postProcessVolume != null && postProcessVolume.profile.TryGet(out colorAdjustments))
        {
            // Sync the slider's intiial position with the current exposure
            if (exposureSlider != null)
            {
                exposureSlider.value = colorAdjustments.postExposure.value;
                exposureSlider.onValueChanged.AddListener(SetPostExposure);
            }
        }
        else
        {
            Debug.LogWarning("Color Adjustments override not found on the assigned Volume.");
        }
    }

    public void SetPostExposure(float value)
    {
        if (colorAdjustments != null) 
        {
            colorAdjustments.postExposure.overrideState = true;
            colorAdjustments.postExposure.value = value;
        }
    }

    private void OnDestroy()
    {
        if (exposureSlider != null)
        {
            exposureSlider.onValueChanged.RemoveListener(SetPostExposure);
        }
    }
}
