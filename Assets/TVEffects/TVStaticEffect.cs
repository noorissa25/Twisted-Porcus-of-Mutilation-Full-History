using UnityEngine;

public class TVStaticEffect : MonoBehaviour
{
    public int resolution = 128; //static texture resolution
    public float refreshRate = 0.04f; //time between static updates
    private Texture2D staticTexture; //texture displayed on the the tv
    private Color32[] pixels; //stores the pixel colors
    private float timer; //tracks time between updates

    private void Start()
    {
        staticTexture = new Texture2D(resolution, resolution); //create the static texture
        staticTexture.filterMode = FilterMode.Point;
        pixels = new Color32[resolution * resolution]; //create an arr to str all the pixels
        GetComponent<Renderer>().material.mainTexture = staticTexture; //apply the texture to the TV screen mat
        GenerateStatic();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= refreshRate)
        {
            //refresh the static when enough time has passed
            GenerateStatic();
            timer = 0f;
        }
    }

    private void GenerateStatic()
    {
        for (int i = 0; i < pixels.Length; i++)
        {
            //generate random grayscale pixels
            byte shade = (byte)Random.Range(0, 256);
            pixels[i] = new Color32(shade, shade, shade, 255);
        }
        staticTexture.SetPixels32(pixels); //update the texture with the new pizel colors
        staticTexture.Apply();
    }
}
