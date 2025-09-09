using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenEffectsScript : MonoBehaviour
{


    private Texture2D redOverlayTexture;

    // Color for the overlay (in this case, red)
    public Color overlayColor = new Color(1f, 0f, 0f, 0.5f); // Red with 50% opacity

    private bool isRed = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Awake()
    {
        // Create a 1x1 red texture
        redOverlayTexture = new Texture2D(1, 1);
        redOverlayTexture.SetPixel(0, 0, overlayColor);
        redOverlayTexture.Apply();
    }

    void OnGUI()
    {
        // Draw the red overlay texture covering the whole screen
        if (isRed) { 
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), redOverlayTexture);
        }
       
    }
}

