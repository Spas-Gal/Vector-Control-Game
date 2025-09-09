using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour

{
    public int state = 0; //state of the camera, 0 = free look in third person, 1 = fixed (during cutscenes for example), 2 = aiming mode?
    public Vector3 fixedCamPos; //location of camera when fixed
    public Vector3 fixedCamRot; //rotation of camera when fixed
    public GameObject playerGO; //main player gameobject


    private const float YMin = -50.0f;
    private const float YMax = 50.0f;

    public Transform lookAt;

    public Transform Player;

    public float distance = 10.0f;
    private float currentX = 0.0f;
    private float currentY = 0.0f;
    public float sensivity = 4.0f;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
  



    }

    void LateUpdate()
    {
        if (state == 0)
        {
            currentX += Input.GetAxis("Mouse X") * sensivity * Time.deltaTime;
            currentY -= Input.GetAxis("Mouse Y") * sensivity * Time.deltaTime;

            currentY = Mathf.Clamp(currentY, YMin, YMax);

            Vector3 Direction = new Vector3(0, 0, -distance);
            Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
            transform.position = lookAt.position + rotation * Direction;

            transform.LookAt(lookAt.position);

        }

        else if (state == 1) //if camera is in fixed state
        {
            transform.position = fixedCamPos;
            transform.eulerAngles = fixedCamRot;
        }
        else if (state == 2)
        {

            currentX += Input.GetAxis("Mouse X") * sensivity * Time.deltaTime;
            currentY -= Input.GetAxis("Mouse Y") * sensivity * Time.deltaTime;

            currentY = Mathf.Clamp(currentY, YMin, YMax);

            Vector3 Direction = new Vector3(0, 0, -distance);
            Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
            transform.position = lookAt.position + rotation * Direction;

            transform.LookAt(lookAt.position);
        }
    }

    public void changeState(int st)
    {
       state = st;
    }

    public void setCam(Vector3 pos, Vector3 rot)
    {
        state = 1;
        fixedCamPos = pos;
        fixedCamRot = rot;
    }
    //public void setCamRelative // should set the camera relative to the location/rotation of the player
}


