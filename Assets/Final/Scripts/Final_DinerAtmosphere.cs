using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.VFX;

// Local Volume의 공간 블렌드에 실내 VFX와 조명의 반응을 맞춘다.
public class Final_DinerAtmosphere : MonoBehaviour
{
    public Volume interiorVolume;
    public BoxCollider roomBounds;
    public VisualEffect jellyBubbles, entranceRipple;
    public Transform entrance;
    public Light[] neonLights;
    public float transitionSeconds=1.1f, entranceCooldown=2.5f;
    public float Presence {get;private set;}
    public int EntranceBursts {get;private set;}
    float lastEntrance=-100;
    float previousStarStillness;
    float[] baseIntensities;
    bool wasInside,wasInteractive;
    Camera view;
    Final_OpeningSequence opening;
    static readonly int StarStillnessProperty=Shader.PropertyToID("_FinalIndoorStarStillness");
    static readonly int PresenceProperty=Shader.PropertyToID("Presence");

    void OnEnable()
    {
        previousStarStillness=Shader.GetGlobalFloat(StarStillnessProperty);
        Shader.SetGlobalFloat(StarStillnessProperty,0);
        view=Camera.main;opening=FindFirstObjectByType<Final_OpeningSequence>();
        baseIntensities=new float[neonLights==null?0:neonLights.Length];
        for(int i=0;i<baseIntensities.Length;i++)if(neonLights[i])baseIntensities[i]=neonLights[i].intensity;
        if(jellyBubbles&&jellyBubbles.HasFloat(PresenceProperty))jellyBubbles.SetFloat(PresenceProperty,0);
    }
    public float EvaluatePresence(Vector3 eye)
    {
        if(!roomBounds||!roomBounds.enabled)return 0;
        float distanceSquared=(roomBounds.ClosestPoint(eye)-eye).sqrMagnitude;
        float blend=interiorVolume?interiorVolume.blendDistance:1.5f;
        return Mathf.Clamp01(1-distanceSquared/Mathf.Max(.0001f,blend*blend));
    }
    void LateUpdate()
    {
        if(!view)view=Camera.main;
        if(view)StepAtmosphere(view.transform.position,Time.deltaTime,!opening||opening.HasControl);
    }
    public void StepAtmosphere(Vector3 eye,float deltaTime,bool interactive)
    {
        float target=EvaluatePresence(eye);
        Presence=Mathf.MoveTowards(Presence,target,Mathf.Max(0,deltaTime)/Mathf.Max(.05f,transitionSeconds));
        if(jellyBubbles&&jellyBubbles.HasFloat(PresenceProperty))jellyBubbles.SetFloat(PresenceProperty,Presence);
        Shader.SetGlobalFloat(StarStillnessProperty,Presence);
        bool inside=roomBounds&&(roomBounds.ClosestPoint(eye)-eye).sqrMagnitude<.000001f;
        // CCTV의 순간적인 시점 전환은 입장으로 취급하지 않는다.
        bool atDoor=entrance&&Mathf.Abs(eye.x-entrance.position.x)<2.2f&&Mathf.Abs(eye.z-entrance.position.z)<1.6f;
        if(interactive&&wasInteractive&&!wasInside&&inside&&atDoor&&Time.time-lastEntrance>=entranceCooldown)
        {
            if(entranceRipple){entranceRipple.Reinit();entranceRipple.Play();}
            lastEntrance=Time.time;EntranceBursts++;
        }
        wasInside=inside;wasInteractive=interactive;
        if(baseIntensities==null)return;
        for(int i=0;i<baseIntensities.Length;i++)if(neonLights[i])
        {
            float breathe=1+.055f*Mathf.Sin(Time.time*.8f+i*2.1f);
            neonLights[i].intensity=baseIntensities[i]*Mathf.Lerp(.35f,1,Presence)*breathe;
        }
    }
    void OnDisable()
    {
        Shader.SetGlobalFloat(StarStillnessProperty,previousStarStillness);
        if(jellyBubbles&&jellyBubbles.HasFloat(PresenceProperty))jellyBubbles.SetFloat(PresenceProperty,0);
        if(baseIntensities==null)return;
        for(int i=0;i<baseIntensities.Length;i++)if(neonLights[i])neonLights[i].intensity=baseIntensities[i];
    }
}
