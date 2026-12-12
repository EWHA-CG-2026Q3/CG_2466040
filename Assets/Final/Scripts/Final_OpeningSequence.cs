using UnityEngine;
using Unity.Mathematics;
using UnityEngine.Splines;

[DefaultExecutionOrder(-100)]
public class Final_OpeningSequence:MonoBehaviour
{
    public Camera view;
    public Final_PlayerController player;
    public Vector3 dinerCenter=new Vector3(3,4.2f,-2);
    public Vector3 cctvPosition=new Vector3(-2.6f,4.1f,-10.4f),cctvTarget=new Vector3(4,1.1f,1);
    public float exteriorSeconds=7,cctvSeconds=3;
    [Header("다이너 외곽 카메라 Spline")]
    public SplineContainer exteriorSpline;
    [HideInInspector]
    public Vector3[] exteriorControlPoints = {
        new Vector3(-17.8f,9.4f,-11.7f), new Vector3(-2,11,-25),
        new Vector3(18,12,-20), new Vector3(26,10,-2),
        new Vector3(18,9,16), new Vector3(3,8.5f,22),
        new Vector3(-14,9,14), new Vector3(-21,11,-2)
    };
    Spline fallbackSpline;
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
            view.transform.LookAt(dinerCenter,Vector3.up);view.fieldOfView=57;
        }
        else{Stage=1;view.transform.position=cctvPosition;view.transform.LookAt(cctvTarget);view.fieldOfView=68;}
    }
    public Vector3 EvaluateExterior(float t)
    {
        float progress=Mathf.Repeat(t,1);
        if(exteriorSpline && exteriorSpline.Spline!=null && exteriorSpline.Spline.Count>=4)
            return (Vector3)exteriorSpline.EvaluatePosition(progress);
        // 구 버전 씬도 Unity Splines 계산으로 재생한다. Final 씬은 저장된 Container를 쓴다.
        if(fallbackSpline==null)
        {
            if(exteriorControlPoints==null||exteriorControlPoints.Length<4)return dinerCenter+new Vector3(0,7,23);
            var positions=new float3[exteriorControlPoints.Length];
            for(int i=0;i<positions.Length;i++)positions[i]=exteriorControlPoints[i];
            fallbackSpline=new Spline(positions,TangentMode.AutoSmooth,true);
        }
        // Unity Splines의 거리 보간을 사용해 같은 시간 동안 거의 같은 거리를 이동한다.
        return (Vector3)fallbackSpline.EvaluatePosition(progress);
    }
    void OnValidate(){fallbackSpline=null;}

    void OnDrawGizmosSelected()
    {
        Gizmos.color=new Color(.1f,.9f,.8f,.7f);
        for(int i=0;i<128;i++)Gizmos.DrawLine(EvaluateExterior(i/128f),EvaluateExterior((i+1)/128f));
        if(exteriorSpline)
            foreach(var knot in exteriorSpline.Spline)Gizmos.DrawWireSphere(exteriorSpline.transform.TransformPoint((Vector3)knot.Position),.25f);
        else if(exteriorControlPoints!=null)foreach(var p in exteriorControlPoints)Gizmos.DrawWireSphere(p,.25f);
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
