using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCScript : MonoBehaviour
{
    //get the head object

    public GameObject obj;

    public Transform head;

    public GameObject communicatorGameObject;

    public CommunicatorScript communicator;

    public GameObject playerGameObject;
    public Transform playerTransform;
    public Movement playerScript;

    public GameObject cameraGameObject;
    public Transform cameraTransform;
    public  CameraScript cameraScript;

    private bool lookingAtPlayer = true;

    private float speed = 4f;

    private bool canTalk = true;

    private int conversationIndex = 0; //keeps track of which conversation the character should initiate if interacted with



      
   

    // Start is called before the first frame update
    void Start()
    {

        playerGameObject = communicator.getPlayerGameObject();
        playerTransform = communicator.getPlayerTransform();
        playerScript = communicator.getPlayerScript();

        cameraGameObject = communicator.getCameraGameObject();
        cameraTransform = communicator.getCameraTransform();
        cameraScript = communicator.getCameraScript();


    }

    // Update is called once per frame
    void Update()
    {
        if (lookingAtPlayer)
        {
            smoothLookAt(playerTransform);
        }
    }

    void smoothLookAt(Transform target)
    {

        //add a restriction for the whole rigid body, if Abs(head.y.rotation - totalmesh.y.rotation) > 45 then dont rotate, avoid head wrapping around the back and cursedly like the character
        //is snapping their neck by turning their head 180 degrees when rotating by making the range of head rotation less than 180 degrees so it always rotates from the front
        var targetRotation = Quaternion.LookRotation(target.position - head.position);

        targetRotation.eulerAngles = new Vector3(head.eulerAngles.x, targetRotation.eulerAngles.y, head.eulerAngles.z);


        
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, speed * Time.deltaTime);


    }

    public void setLookingAtPlayer(bool val)
    {
        lookingAtPlayer = val;
    }

    void checkCamLookingAt()
    {
        
    }

    public void interact()
    {
        if (canTalk)
        {
            initConversation(); 
        }


        
    }

    public void die()
    {
        //go into ragdoll mode i guess
        //maybe only die if the acceleration is greater than a certain amount of Gs
    }
    void initConversation()
    {

    }
}
