using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CommunicatorScript : MonoBehaviour
{
    public GameObject playerGameObject;
    public Transform playerTransform;
    public Movement playerScript;

    public GameObject cameraGameObject;
    public Transform cameraTransform;
    public CameraScript cameraScript;

    public TextManagerScript bodyTextScript;


    public TextManagerScript speakerTextScript;

    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public GameObject getPlayerGameObject()
    {
        return playerGameObject;
    }
    public Transform getPlayerTransform()
    {
        return playerTransform;
    }

    public Movement getPlayerScript()
    {
        return playerScript;
    }

    public GameObject getCameraGameObject()
    {
        return cameraGameObject;
    }
    public Transform getCameraTransform()
    {
        return cameraTransform;
    }

    public CameraScript getCameraScript()
    {
        return cameraScript;
    }

    
    public TextManagerScript getBodyTextScript()
    {
        return bodyTextScript;
    }

    public TextManagerScript getSpeakerTextScript()
    {
        return speakerTextScript;
    }


}
