using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextManagerObjectScript : MonoBehaviour

    
{



    public GameObject cameraObj;
    public GameObject playerObj;

    public CameraScript cameraScript;
    public Movement playerScript;




    //get text body
    //get speaker name text
    

   // get the gameobject/armature (for procedural animation) of every NPC speaker as well as the main character

    
    // Start is called before the first frame update
    void Start()
    {
        cameraScript = cameraObj.GetComponent<CameraScript>();
        playerScript = playerObj.GetComponent<Movement>();


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void start_conversation_1()
    {
        /**
        set camera nagle to desired position
        speaker.changeText("ur mom"); //changeText method should reset outputStr and change the text variable to the new text
        body.changeText("u are the worst person ever!"); //same method for both instances of objects
        copy and paste the three lines of code, you don't need ot copy camera angle if doesn't change
        **/

        cameraScript.setCam(new Vector3(0,0, 0), new Vector3(0, 0, 0));

    }
    
}
