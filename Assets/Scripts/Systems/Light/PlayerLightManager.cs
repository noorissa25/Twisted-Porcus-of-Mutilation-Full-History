using UnityEngine;

public class PlayerLightManager : MonoBehaviour
{
    public static PlayerLightManager Instance;
    public bool lightsAreOn = false; 
    
    void Awake()
    {
        if(Instance == null)
        {
            Instance = this; 
        }
    }

    public void ToggleLights(bool state)
    {
        lightsAreOn = state;
    }
}
