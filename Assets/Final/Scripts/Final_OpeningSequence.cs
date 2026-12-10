using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class Final_OpeningSequence:MonoBehaviour
{
    public Camera view;
    public Final_PlayerController player;
    public Vector3 dinerCenter=new Vector3(3,4.2f,-2);
    public Vector3 cctvPosition=new Vector3(-2.6f,4.1f,-10.4f),cctvTarget=new Vector3(4,1.1f,1);
    public float exteriorSeconds=7,cctvSeconds=3;
    [Header("다이너 외곽을 보여 주는 폐곡선 제어점 (월드 좌표)")]
    public Vector3[] exteriorControlPoints = {
        new Vector3(-17.8f,9.4f,-11.7f), new Vector3(-2,11,-25),
        new Vector3(18,12,-20), new Vector3(26,10,-2),
        new Vector3(18,9,16), new Vector3(3,8.5f,22),
        new Vector3(-14,9,14), new Vector3(-21,11,-2)
    };
    Transform originalParent;
    Vector3 originalPosition;
    Quaternion originalRotation;
    float originalFov,start;
    bool restored;
    public int Stage{get;private set;}
    public bool HasControl=>restored;
    void Start()
    {
        if(!view)view=Camera.main;if(!player)player=FindFirstObjectByType<Final_PlayerController>();
        if(!view){enabled=false;return;}
        originalParent=view.transform.parent;originalPosition=view.transform.localPosition;originalRotation=view.transform.localRotation;originalFov=view.fieldOfView;
        if(player)player.enabled=false;
        view.transform.SetParent(null,true);start=Time.time;Stage=0;ApplyView(0);
    }
    void Update()
    {
        if(restored)return;
        float elapsed=Time.time-start;
        if(elapsed>=exteriorSeconds+cctvSeconds){Restore();return;}
        ApplyView(elapsed);
    }
    public void ApplyView(float elapsed)
    {
        if(elapsed<exteriorSeconds)
        {
            Stage=0;float t=Mathf.Clamp01(elapsed/exteriorSeconds);
            view.transform.position=EvaluateExterior(t);
            view.transform.LookAt(dinerCenter);view.fieldOfView=57;
        }
        else{Stage=1;view.transform.position=cctvPosition;view.transform.LookAt(cctvTarget);view.fieldOfView=68;}
    }
    public Vector3 EvaluateExterior(float t)
    {
        if(exteriorControlPoints==null||exteriorControlPoints.Length<4)return dinerCenter+new Vector3(0,7,23);
        int n=exteriorControlPoints.Length;
        float u=Mathf.Repeat(t,1)*n;int i=Mathf.FloorToInt(u);u-=i;
        Vector3 a=exteriorControlPoints[(i+n-1)%n],b=exteriorControlPoints[i%n],c=exteriorControlPoints[(i+1)%n],d=exteriorControlPoints[(i+2)%n];
        return .5f*((2*b)+(-a+c)*u+(2*a-5*b+4*c-d)*u*u+(-a+3*b-3*c+d)*u*u*u);
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color=new Color(.1f,.9f,.8f,.7f);
        for(int i=0;i<128;i++)Gizmos.DrawLine(EvaluateExterior(i/128f),EvaluateExterior((i+1)/128f));
        if(exteriorControlPoints!=null)foreach(var p in exteriorControlPoints)Gizmos.DrawWireSphere(p,.25f);
    }
    public void Restore()
    {
        if(restored||!view)return;restored=true;Stage=2;
        view.transform.SetParent(originalParent,false);view.transform.localPosition=originalPosition;view.transform.localRotation=originalRotation;view.fieldOfView=originalFov;
        if(player)player.enabled=true;
    }
    void OnGUI()
    {
        if(restored||Stage!=1)return;
        float w=Screen.width,h=Screen.height;GUI.color=new Color(.08f,.15f,.13f,.09f);
        for(int y=0;y<h;y+=4)GUI.DrawTexture(new Rect(0,y,w,1),Texture2D.whiteTexture);
        GUI.color=new Color(.7f,1,.8f,.8f);var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.Max(14,Screen.height/48)};
        GUI.Label(new Rect(w*.035f,h*.055f,w*.5f,50),"CAM 03   /   DINER INTERIOR",style);
        GUI.Label(new Rect(w*.035f,h*.89f,w*.5f,50),"REC  ●     "+System.DateTime.Now.ToString("HH:mm:ss"),style);GUI.color=Color.white;
    }
    void OnDisable(){if(Application.isPlaying)Restore();}
}
