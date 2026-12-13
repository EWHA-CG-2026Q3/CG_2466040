using UnityEngine;
using UnityEngine.InputSystem;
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
    [System.Serializable]
    public class ReviewShot
    {
        public string title;
        public SplineContainer path;
        public Vector3 focus;
        [Min(.1f)] public float seconds=10;
        public float fieldOfView=68;
        public Final_RequirementLabel[] labels;
    }
    [Header("앞 30초 채점 대상 확인")]
    public ReviewShot[] reviewShots;
    public float ReviewDuration
    {
        get {float total=0;if(reviewShots!=null)foreach(var shot in reviewShots)if(shot!=null&&shot.path)total+=Mathf.Max(.1f,shot.seconds);return total;}
    }
    public float OpeningDuration=>ReviewDuration+exteriorSeconds+cctvSeconds;
    public int ReviewIndex {get;private set;}=-1;
    bool previousLabelsShown,reviewing;
    float reviewLocalTime,reviewShotDuration,openingElapsed;
    Spline fallbackSpline;
    Transform originalParent;
    Vector3 originalPosition;
    Quaternion originalRotation;
    float originalFov,start;
    bool restored;
    bool returnMouseCaptured;
    Transform playerViewParent;
    Vector3 playerViewPosition;
    Quaternion playerViewRotation;
    float playerViewFov;
    public bool IsCctv {get;private set;}
    public int Stage{get;private set;}
    public bool HasControl=>restored&&!IsCctv;
    void Start()
    {
        if(!view)view=Camera.main;if(!player)player=FindFirstObjectByType<Final_PlayerController>();
        if(!view){enabled=false;return;}
        previousLabelsShown=Final_RequirementLabel.show;
        originalParent=view.transform.parent;originalPosition=view.transform.localPosition;originalRotation=view.transform.localRotation;originalFov=view.fieldOfView;
        if(player)player.enabled=false;
        view.transform.SetParent(null,true);start=Time.time;Stage=0;ApplyView(0);
    }
    void Update()
    {
        if(restored)
        {
            if(Keyboard.current!=null&&Keyboard.current.cKey.wasPressedThisFrame)ToggleCctv();
            return;
        }
        float elapsed=Time.time-start;
        if(elapsed>=OpeningDuration){Restore();return;}
        ApplyView(elapsed);
    }
    public void ApplyView(float elapsed)
    {
        openingElapsed=elapsed;
        float reviewTime=elapsed;
        if(reviewShots!=null)for(int i=0;i<reviewShots.Length;i++)
        {
            var shot=reviewShots[i];if(shot==null||!shot.path)continue;
            float duration=Mathf.Max(.1f,shot.seconds);
            if(reviewTime<duration)
            {
                Stage=3;ReviewIndex=i;reviewing=true;reviewLocalTime=reviewTime;reviewShotDuration=duration;
                Final_RequirementLabel.reviewMode=true;Final_RequirementLabel.reviewFocus=shot.labels;Final_RequirementLabel.show=true;
                float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(reviewTime/duration));
                view.transform.position=(Vector3)shot.path.EvaluatePosition(t);
                view.transform.LookAt(shot.focus,Vector3.up);view.fieldOfView=shot.fieldOfView;
                return;
            }
            reviewTime-=duration;
        }
        EndReview();elapsed-=ReviewDuration;
        if(elapsed<exteriorSeconds)
        {
            Stage=0;float t=Mathf.Clamp01(elapsed/exteriorSeconds);
            view.transform.position=EvaluateExterior(t);
            view.transform.LookAt(dinerCenter,Vector3.up);view.fieldOfView=57;
        }
        else{Stage=1;view.transform.position=cctvPosition;view.transform.LookAt(cctvTarget);view.fieldOfView=68;}
    }
    void EndReview()
    {
        ReviewIndex=-1;Final_RequirementLabel.reviewMode=false;Final_RequirementLabel.reviewFocus=null;
        if(reviewing){Final_RequirementLabel.show=previousLabelsShown;reviewing=false;}
    }
    public void ToggleCctv()
    {
        if(!restored||!view)return;
        if(IsCctv){ReturnToPlayer();return;}
        playerViewParent=view.transform.parent;
        playerViewPosition=view.transform.localPosition;playerViewRotation=view.transform.localRotation;
        playerViewFov=view.fieldOfView;returnMouseCaptured=player&&player.LookCaptured;
        if(player)player.enabled=false;
        view.transform.SetParent(null,true);IsCctv=true;Stage=1;
        view.transform.position=cctvPosition;view.transform.LookAt(cctvTarget);view.fieldOfView=68;
    }
    public void ReturnToPlayer()
    {
        if(!IsCctv||!view)return;
        view.transform.SetParent(playerViewParent,false);
        view.transform.localPosition=playerViewPosition;view.transform.localRotation=playerViewRotation;view.fieldOfView=playerViewFov;
        IsCctv=false;Stage=2;
        if(player){player.enabled=true;player.CaptureMouse(returnMouseCaptured);}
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
        if(reviewShots!=null)foreach(var shot in reviewShots)if(shot!=null&&shot.path)
        {
            Gizmos.color=new Color(1,.7f,.2f,.85f);
            for(int k=0;k<80;k++)Gizmos.DrawLine((Vector3)shot.path.EvaluatePosition(k/80f),(Vector3)shot.path.EvaluatePosition((k+1)/80f));
            foreach(var knot in shot.path.Spline)Gizmos.DrawWireSphere(shot.path.transform.TransformPoint((Vector3)knot.Position),.08f);
        }
        Gizmos.color=new Color(.1f,.9f,.8f,.7f);
        for(int i=0;i<128;i++)Gizmos.DrawLine(EvaluateExterior(i/128f),EvaluateExterior((i+1)/128f));
        if(exteriorSpline)
            foreach(var knot in exteriorSpline.Spline)Gizmos.DrawWireSphere(exteriorSpline.transform.TransformPoint((Vector3)knot.Position),.25f);
        else if(exteriorControlPoints!=null)foreach(var p in exteriorControlPoints)Gizmos.DrawWireSphere(p,.25f);
    }
    public void Restore()
    {
        if(restored||!view)return;EndReview();restored=true;Stage=2;
        view.transform.SetParent(originalParent,false);view.transform.localPosition=originalPosition;view.transform.localRotation=originalRotation;view.fieldOfView=originalFov;
        if(player)player.enabled=true;
    }
    void OnGUI()
    {
        float w=Screen.width,h=Screen.height;
        if(Stage==3&&ReviewIndex>=0)
        {
            var title=new GUIStyle(GUI.skin.label){fontSize=Mathf.Max(16,Screen.height/45),alignment=TextAnchor.MiddleCenter};
            GUI.color=new Color(.7f,1,1,.95f);
            GUI.Label(new Rect(0,h*.035f,w,60),reviewShots[ReviewIndex].title,title);GUI.color=Color.white;
        }
        if(!restored&&ReviewDuration>0)
        {
            float fade=Stage==3?1-Mathf.Min(Mathf.Clamp01(reviewLocalTime/.4f),Mathf.Clamp01((reviewShotDuration-reviewLocalTime)/.4f)):1-Mathf.Clamp01((openingElapsed-ReviewDuration)/.4f);
            if(fade>0){GUI.color=new Color(0,0,0,fade);GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
        }
        if(Stage!=1)return;GUI.color=new Color(.08f,.15f,.13f,.09f);
        for(int y=0;y<h;y+=4)GUI.DrawTexture(new Rect(0,y,w,1),Texture2D.whiteTexture);
        GUI.color=new Color(.7f,1,.8f,.8f);var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.Max(14,Screen.height/48)};
        GUI.Label(new Rect(w*.035f,h*.055f,w*.5f,50),"CAM 03   /   DINER INTERIOR"+(IsCctv?"     [C] 플레이어로 돌아가기":""),style);
        GUI.Label(new Rect(w*.035f,h*.89f,w*.5f,50),"REC  ●     "+System.DateTime.Now.ToString("HH:mm:ss"),style);GUI.color=Color.white;
    }
    void OnDisable(){EndReview();if(Application.isPlaying){if(IsCctv)ReturnToPlayer();else Restore();}}
}
