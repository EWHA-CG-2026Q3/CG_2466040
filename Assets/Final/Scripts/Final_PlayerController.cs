using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Final_PlayerController : MonoBehaviour
{
    public Transform view;
    public float moveSpeed=2.8f, runMultiplier=1.7f, sensitivity=.11f;
    public float jumpHeight=1.2f, gravity=-18;
    public bool jumpWithW=true;
    CharacterController controller;
    float pitch, verticalSpeed;
    bool captured,settingsOpen,skipLook;
    Rect settingsRect;
    public bool LookCaptured=>captured;
    public bool SettingsOpen=>settingsOpen;
    public static float SlimeSpeedMultiplier=1;
    public void CaptureMouse(bool capture)
    {
        captured=capture;skipLook=true;
        Cursor.lockState=capture?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!capture;
    }
    public void SetSettings(bool open){settingsOpen=open;CaptureMouse(!open);}
    public void AdjustSpeed(float amount){moveSpeed=Mathf.Clamp(moveSpeed+amount,1.2f,8);}
    public void ApplyLook(Vector2 mouseDelta)
    {
        Vector2 delta=mouseDelta*sensitivity;lookInput+=delta.magnitude;
        transform.Rotate(0,delta.x,0);pitch=Mathf.Clamp(pitch-delta.y,-78,78);
        if(view)view.localRotation=Quaternion.Euler(pitch,0,0);
    }
    public int jumps {get;private set;}
    public float lookInput {get;private set;}
    void OnEnable()
    {
        controller=GetComponent<CharacterController>();
        if(!view&&Camera.main)view=Camera.main.transform;
        if(view)pitch=Mathf.DeltaAngle(0,view.IsChildOf(transform)?view.localEulerAngles.x:view.eulerAngles.x);
        transform.rotation=Quaternion.Euler(0,transform.eulerAngles.y,0);
        if(view)view.localRotation=Quaternion.Euler(pitch,0,0);
        CaptureMouse(true);
    }
    void Update()
    {
        var keys=Keyboard.current;var mouse=Mouse.current;if(keys==null||mouse==null)return;
        if(keys.f1Key.wasPressedThisFrame)SetSettings(!settingsOpen);
        if(keys.escapeKey.wasPressedThisFrame){settingsOpen=false;CaptureMouse(false);}
        if(!settingsOpen&&!captured&&mouse.leftButton.wasPressedThisFrame)CaptureMouse(true);
        if(settingsOpen||!captured)return;
        if(skipLook)skipLook=false;else ApplyLook(mouse.delta.ReadValue());
        if(Mathf.Abs(mouse.scroll.ReadValue().y)>.01f)AdjustSpeed(Mathf.Clamp(mouse.scroll.ReadValue().y/120f,-1,1)*.35f);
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
    public void Bounce(float speed){verticalSpeed=Mathf.Max(verticalSpeed,speed);jumps++;}
    void OnGUI()
    {
        if(!settingsOpen)return;
        settingsRect=new Rect((Screen.width-420)*.5f,(Screen.height-290)*.5f,420,290);
        GUILayout.BeginArea(settingsRect,GUI.skin.window);
        GUILayout.Label("이동 · 시점 설정");GUILayout.Space(12);
        GUILayout.Label("이동 속도  "+moveSpeed.ToString("F1"));moveSpeed=GUILayout.HorizontalSlider(moveSpeed,1.2f,8);
        GUILayout.Space(8);GUILayout.Label("마우스 감도  "+sensitivity.ToString("F2"));sensitivity=GUILayout.HorizontalSlider(sensitivity,.035f,.28f);
        GUILayout.Space(8);GUILayout.Label("슬라임 이동 속도  "+SlimeSpeedMultiplier.ToString("F2")+"x");SlimeSpeedMultiplier=GUILayout.HorizontalSlider(SlimeSpeedMultiplier,.25f,1.75f);
        GUILayout.Space(15);if(GUILayout.Button("돌아가기 (F1)"))SetSettings(false);
        GUILayout.Label("휠: 이동 속도  /  Shift: 달리기  /  Esc: 마우스 해제");GUILayout.EndArea();
    }
    void OnApplicationFocus(bool focused){if(!focused)CaptureMouse(false);}
    void OnDisable(){settingsOpen=false;CaptureMouse(false);}
}
