using UnityEngine;
using UnityEngine.InputSystem;

// Surface-distance ring, reversed from an expanding shield ripple: rim -> focus -> receiver beam.
public class Final_DishPulse:MonoBehaviour
{
    public enum Phase{Idle,Charging,Firing}
    public Transform receiverTip;
    public Renderer ring,beam,core;
    public ParticleSystem idleParticles;
    public Light receiverLight;
    [Min(.1f)]public float chargeSeconds=1.35f,beamSeconds=1;
    public bool automaticPulse=true;
    [Min(2.5f)]public float automaticInterval=4;
    public float rimRadius=1.27f,beamLength=7,clickDistance=18;
    public Phase CurrentPhase{get;private set;}
    public float CurrentRadius{get;private set;}
    public float ChargeProgress{get;private set;}
    public int Activations{get;private set;}
    public int CompletedBursts{get;private set;}
    public bool IsAimedAt{get;private set;}
    public bool Busy=>CurrentPhase!=Phase.Idle;
    MaterialPropertyBlock ringProperties,beamProperties;
    Final_OpeningSequence opening;
    Final_PlayerController player;
    Camera cameraView;
    float started=-1000,nextAutomatic;
    public int AutomaticActivations{get;private set;}
    void OnEnable(){nextAutomatic=Time.time+Mathf.Max(2.5f,automaticInterval);}
    bool previousCapture;
    void Awake()
    {
        ringProperties=new MaterialPropertyBlock();beamProperties=new MaterialPropertyBlock();
        opening=FindFirstObjectByType<Final_OpeningSequence>();player=FindFirstObjectByType<Final_PlayerController>();
        cameraView=Camera.main;CurrentPhase=Phase.Idle;ResetVisuals();
    }
    bool CanUse()=>!opening||opening.HasControl;
    public bool MatchesRay(Ray ray)
    {
        if(!Physics.Raycast(ray,out var hit,clickDistance,~0,QueryTriggerInteraction.Ignore))return false;
        return hit.collider.transform==transform||hit.collider.transform.IsChildOf(transform);
    }
    public bool TryFire(Ray ray){return MatchesRay(ray)&&TryActivate();}
    public bool TryActivate()
    {
        if(!CanUse())return false;
        return BeginPulse();
    }
    bool BeginPulse()
    {
        if(Busy)return false;
        started=Time.time;CurrentPhase=Phase.Charging;Activations++;ApplyElapsed(0);return true;
    }
    void Update()
    {
        var mouse=Mouse.current;IsAimedAt=false;
        if(!cameraView)cameraView=Camera.main;
        bool captured=player?player.LookCaptured:Cursor.lockState==CursorLockMode.Locked;
        if(cameraView&&mouse!=null&&CanUse()&&(!player||!player.SettingsOpen))
        {
            Ray ray=captured?cameraView.ViewportPointToRay(new Vector3(.5f,.5f)):cameraView.ScreenPointToRay(mouse.position.ReadValue());
            IsAimedAt=MatchesRay(ray);
            // A click used to recapture the cursor must not also discharge the antenna.
            if(mouse.leftButton.wasPressedThisFrame&&(!player||previousCapture)&&IsAimedAt)TryActivate();
        }
        previousCapture=captured;
        if(Busy)ApplyElapsed(Time.time-started);
        if(automaticPulse&&Time.time>=nextAutomatic)
        {
            if(BeginPulse())AutomaticActivations++;
            nextAutomatic=Time.time+Mathf.Max(automaticInterval,chargeSeconds+beamSeconds+.1f);
        }
    }
    public void ApplyElapsed(float elapsed)
    {
        if(elapsed>=chargeSeconds+beamSeconds)
        {
            if(CurrentPhase!=Phase.Idle)CompletedBursts++;
            CurrentPhase=Phase.Idle;ChargeProgress=0;ResetVisuals();return;
        }
        if(elapsed<chargeSeconds)
        {
            CurrentPhase=Phase.Charging;float t=Mathf.Clamp01(elapsed/chargeSeconds);ChargeProgress=t;
            // Last quarter lifts the shrinking ring from the bowl to its raised receiver.
            float radial=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/.86f));
            CurrentRadius=Mathf.Lerp(rimRadius,.018f,radial);
            float lift=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-.74f)/.26f))*receiverTip.localPosition.y;
            ring.gameObject.SetActive(true);ringProperties.SetFloat("_Progress",t);ringProperties.SetFloat("_Radius",CurrentRadius);ringProperties.SetFloat("_Lift",lift);ringProperties.SetFloat("_Visibility",Mathf.SmoothStep(0,1,t/.08f));ring.SetPropertyBlock(ringProperties);
            beam.gameObject.SetActive(false);core.gameObject.SetActive(true);core.transform.localScale=Vector3.one*Mathf.Lerp(.025f,.15f,t*t);
            SetEmission(Mathf.Lerp(4,11,t));if(receiverLight)receiverLight.intensity=Mathf.Lerp(.45f,2,t*t);
        }
        else
        {
            if(CurrentPhase!=Phase.Firing&&idleParticles)idleParticles.Emit(10);
            CurrentPhase=Phase.Firing;ChargeProgress=1;ring.gameObject.SetActive(false);beam.gameObject.SetActive(true);
            float t=(elapsed-chargeSeconds)/beamSeconds;
            float envelope=Mathf.SmoothStep(0,1,t/.065f)*(1-Mathf.SmoothStep(0,1,(t-.76f)/.24f));
            beamProperties.SetFloat("_Intensity",envelope);beam.SetPropertyBlock(beamProperties);beam.transform.localScale=new Vector3(1,beamLength,1);
            core.transform.localScale=Vector3.one*(.15f*envelope+.025f);if(receiverLight)receiverLight.intensity=.45f+2.4f*envelope;SetEmission(4+14*envelope);
        }
    }
    void SetEmission(float rate){if(idleParticles){var emission=idleParticles.emission;emission.rateOverTime=rate;}}
    void ResetVisuals()
    {
        if(ring)ring.gameObject.SetActive(false);if(beam)beam.gameObject.SetActive(false);
        if(core){core.gameObject.SetActive(true);core.transform.localScale=Vector3.one*.025f;}
        SetEmission(4);if(receiverLight)receiverLight.intensity=.45f;CurrentRadius=rimRadius;
    }
    void OnDisable(){CurrentPhase=Phase.Idle;ResetVisuals();}
    void OnGUI()
    {
        if(!CanUse()||!IsAimedAt||(player&&(!player.LookCaptured||player.SettingsOpen)))return;
        var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.Max(15,Screen.height/52),alignment=TextAnchor.MiddleCenter};
        GUI.color=new Color(.4f,1,1,.9f);GUI.DrawTexture(new Rect(Screen.width*.5f-2,Screen.height*.5f-2,4,4),Texture2D.whiteTexture);
        string label=CurrentPhase==Phase.Charging?"안테나 · 에너지 수렴 중":CurrentPhase==Phase.Firing?"안테나 · 빔 송신 중":"[왼쪽 클릭]  안테나 충전 · 빔 송신";
        GUI.Label(new Rect(0,Screen.height*.76f,Screen.width,35),label,style);GUI.color=Color.white;
    }
}
