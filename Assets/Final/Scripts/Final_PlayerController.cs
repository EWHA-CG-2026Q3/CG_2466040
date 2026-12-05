using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Final_PlayerController : MonoBehaviour
{
    public Transform view;
    public float moveSpeed=3.4f, runMultiplier=1.7f, sensitivity=.16f;
    public float jumpHeight=1.2f, gravity=-18;
    public bool jumpWithW=true;
    CharacterController controller;
    float pitch, verticalSpeed;
    public int jumps {get;private set;}
    public float lookInput {get;private set;}
    void OnEnable()
    {
        controller=GetComponent<CharacterController>();
        if(!view&&Camera.main)view=Camera.main.transform;
        if(view)pitch=Mathf.DeltaAngle(0,view.eulerAngles.x);
        transform.rotation=Quaternion.Euler(0,transform.eulerAngles.y,0);
        if(view)view.localRotation=Quaternion.Euler(pitch,0,0);
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
    }
    void Update()
    {
        var keys=Keyboard.current;var mouse=Mouse.current;if(keys==null||mouse==null)return;
        bool drag=mouse.leftButton.isPressed||mouse.rightButton.isPressed;
        if(keys.escapeKey.wasPressedThisFrame)drag=false;
        Cursor.lockState=drag?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!drag;
        if(drag&&!mouse.leftButton.wasPressedThisFrame&&!mouse.rightButton.wasPressedThisFrame)
        {
            Vector2 delta=mouse.delta.ReadValue()*sensitivity;
            lookInput+=delta.magnitude;
            transform.Rotate(0,delta.x,0);pitch=Mathf.Clamp(pitch-delta.y,-78,78);
            if(view)view.localRotation=Quaternion.Euler(pitch,0,0);
        }
        float x=(keys.dKey.isPressed||keys.rightArrowKey.isPressed?1:0)-(keys.aKey.isPressed||keys.leftArrowKey.isPressed?1:0);
        float z=(keys.wKey.isPressed||keys.upArrowKey.isPressed?1:0)-(keys.sKey.isPressed||keys.downArrowKey.isPressed?1:0);
        if(controller.isGrounded&&verticalSpeed<0)verticalSpeed=-2;
        if(controller.isGrounded&&(keys.spaceKey.wasPressedThisFrame||(jumpWithW&&keys.wKey.wasPressedThisFrame)))
        { verticalSpeed=Mathf.Sqrt(2*Mathf.Abs(gravity)*jumpHeight);jumps++; }
        verticalSpeed+=gravity*Time.deltaTime;
        Vector3 motion=transform.TransformDirection(Vector3.ClampMagnitude(new Vector3(x,0,z),1))*moveSpeed*(keys.shiftKey.isPressed?runMultiplier:1);
        motion.y=verticalSpeed;var flags=controller.Move(motion*Time.deltaTime);
        if((flags&CollisionFlags.Above)!=0&&verticalSpeed>0)verticalSpeed=0;
    }
    void OnDisable(){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
}
