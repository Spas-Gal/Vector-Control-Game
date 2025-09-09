using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{

    /**
     * Documentation:
     * Script that controls the movement of the character. i.e. walking, running, jumping, sprinting
     * 
     * Basic Conditions & Phenotypes:
     * Rip off the Genshin/HSR movement system. Since it's a third person game, characters can only move forward; characters will quickly rotate 
     * into the direction they will move. This rotation should be practically instant to allow for fast movement and complex dodges
     * The character can simply jump
     * The character can sprint, using stamina (there is a walk option in genshin, but ignore that for now) and the start of the sprint is a dash that
     * is instantaneously quicker than the full sprint.
     * 
     * Structure and Genotype of Code:
     * Basic inputs using calls to keydown functions to determine buttons pressed. When key is pressed, character rotates in movement direction quickly then moves. If 
     * direction is the same, dont rotate to save computation power. Movement based on camera's y rotation with forward being y direction of camera
     * When space is prsesed, character y velocity changes if grounded (colliding with plane mesh or other objects labeled "ground"
     * When sprint key is pressed, character should initially dash with velocity quickly decaying to a coasting sprint speed
     * 
     **/
    // Start is called before the first frame update
    private float ninety = Mathf.PI / 2; //90 degrees in radians
    private int turningDirection = 0; //the direction that the guy will turn
    public Transform camera;
    private bool turning = false;
    private bool movement = false;

    private int state = 0; //state is what mode the user is in, 0 is free move/running, 1 is aiming


    private CameraScript cam;

    private float rotationSpeed = 0.04f; //amount of degrees to rotate per update


    private float speed = 4f;

    private float maxSpeed = 10f; //current max speed of player changes depending on aiming mode. Value sohuld be based on baseSpeed

    private float baseSpeed = 10f; //highest possible max speed, should be a constant. 


    public Transform head; //delete later

    public bool talking = false;

    private bool[] buttonsHeld = { false, false, false, false }; //w, d, s, a 

    void Start()
    {
        cam = camera.gameObject.GetComponent<CameraScript>(); 

    }


    // Update is called once per frame
    void Update()

    {

        // head.LookAt(camera);//delete later

        movement = false; //if a movement button is pressed
        turning = false;



        if (Input.GetKeyDown(KeyCode.W))
        {
            buttonsHeld[0] = true;
        }

        else if (Input.GetKeyUp(KeyCode.W))
        {
            buttonsHeld[0] = false;
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            buttonsHeld[1] = true;
        }

        else if (Input.GetKeyUp(KeyCode.D))
        {
            buttonsHeld[1] = false;
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            buttonsHeld[2] = true;
        }

        else if (Input.GetKeyUp(KeyCode.S))
        {
            buttonsHeld[2] = false;
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            buttonsHeld[3] = true;
        }

        else if (Input.GetKeyUp(KeyCode.A))
        {
            buttonsHeld[3] = false;
        }

        if (buttonsHeld[0]) 
        {
            turning = true;
            turningDirection = 0;
            Debug.Log("W");
            movement = true;

        }
        if (buttonsHeld[1])
        {
            turning = true;
            turningDirection = 10;
            Debug.Log("D");
            movement = true;
        }
        if (buttonsHeld[2])
        {
            turning = true;
            turningDirection = 20;
            Debug.Log("S");
            movement = true;
        }
        if (buttonsHeld[3]) {
            turning = true;
            turningDirection = 30;
            Debug.Log("A");
            movement = true;
        }


        //Debug.Log(state);
        RaycastHit hit;
        //casts the ray from the player model in the direction of the camera
        bool hasHit = Physics.Raycast(transform.position, camera.forward, out hit, maxDistance: 400); //maxDistance should be the range

        if (Input.GetKeyDown(KeyCode.E)) {

            if (hasHit) //avoid nullreferenceexception
            {
                GameObject npcObj = hit.transform.gameObject;



                if (npcObj != null) //Maybe optimize this code later so it doesn't call comparison twice once for if statemnet and once for actual method/assignment
                {


                    if (npcObj.GetComponent<NPCScript>() != null) //if it hit a gameobject
                    {
                        npcObj.GetComponent<NPCScript>().interact();
                    }
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            //has no effect if state = 1, camera is fixed
            SwitchAimingMode();
        }


        if (state == 0 && turning)
        {
            Turn(turningDirection);
        }
        else if (state == 2)
        {
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, camera.eulerAngles.y, transform.eulerAngles.z); //matches y rotation with camera y rotation in aiming mode
        }


        AccelDeccel(movement);
        if (state == 0)
        {
            transform.position += transform.forward * Time.deltaTime * speed;
        }

        else if (state == 2)
        {
           
            float movementDirection = turningDirection * (Mathf.PI/2);


            Vector3 newForward = new Vector3(Mathf.Sin(movementDirection), 0, Mathf.Cos(movementDirection));

            transform.position += newForward * Time.deltaTime * speed;
        }
        //if movement button is pressed, accelerate, otherwise decelerate. Note this only works for start and stop, doesn't make character deccelerate when switching directions, only start and stopping

  
    }

    private void AccelDeccel(bool isAccelerating)
    {
        float accelerationValue = 0.2f; //how much to add to the speed, how fast the character acclew
        float deccelerationValue = 0.2f; //how much to decrease the speed, how fast the character decels
        
        if (isAccelerating)
        {
            speed += accelerationValue;
            if (speed > maxSpeed)
            {
                speed = maxSpeed;
            }
        }
        else
        {
            speed -= deccelerationValue;
            if (speed < 0)
            {
                speed = 0;
            }

        }
    }

    private void Turn(int dir) //turns character to direction uses cosine for direciton, 0 is forward, 1 is left, 2 is backward, 3 is right (All relative to camera y direction)
        //don't turn all the way, turn 1/2, 1/4, 1/8, etc. Turn some fraction of the way to give the illusion of movement.
        //use quaternions or something what
    {
        float cameraRotation = camera.eulerAngles.y;
        
        // Get the current rotation of the object to rotate
        float currentRotation = transform.eulerAngles.y;

        float directionAddition = 9 * dir; //adds degrees, multiplied by 90 (dir is multiplied by 10 to avoid floats so multiply by 9 instead of 90)

        float targetRotation = cameraRotation + directionAddition;

        float diff = currentRotation - targetRotation;


        if (Mathf.Abs(diff) < (rotationSpeed)) { transform.eulerAngles = new Vector3(transform.eulerAngles.x, targetRotation, transform.eulerAngles.z); turning = false; }

        else
        {
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, Mathf.LerpAngle(currentRotation, targetRotation, rotationSpeed * Mathf.Abs(diff) * Time.deltaTime), transform.eulerAngles.z);
        }


    }

    private void SwitchAimingMode()
    {
        if (state == 0) //if in free movement
        {
            //turn back to aiming
            state = 2;
            cam.changeState(2);
            maxSpeed = baseSpeed;

            Time.timeScale = 0.5f;
        }
        else if (state == 2) //if in aiming mode
        {
            //turn back to free movement
            state = 0;
            cam.changeState(0);
            maxSpeed = baseSpeed;

            Time.timeScale = 1.0f;

        }
    }

}

