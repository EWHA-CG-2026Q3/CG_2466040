using UnityEngine;
using System.Collections.Generic;

public class Final_AlienInteractable:MonoBehaviour
{
    public enum Action{Dance,Gravity,Treats,Prism}
    public Action action;
    public string label="Alien device";
    public float range=3;
    public Transform movingPart;
    public Light accent;
    public ParticleSystem particles;
    public GameObject capsulePrefab;
    public int Activations{get;private set;}
    public bool Active{get;private set;}
    float activeUntil,lastUse=-10;
    public int AffectedCount=>affected.Count;
    AudioSource audioSource;
    readonly List<Rigidbody> affected=new List<Rigidbody>();
    readonly Dictionary<Rigidbody,bool> previousGravity=new Dictionary<Rigidbody,bool>();
    public void Interact()
    {
        if(Time.time-lastUse<.3f)return;lastUse=Time.time;
        Activations++;
        switch(action)
        {
            case Action.Dance:
                Active=!Active;foreach(var alien in FindObjectsByType<Final_DancingAlien>(FindObjectsSortMode.None))alien.dancing=Active;
                if(!audioSource){audioSource=gameObject.AddComponent<AudioSource>();audioSource.spatialBlend=1;audioSource.minDistance=2;audioSource.maxDistance=18;audioSource.volume=.2f;audioSource.loop=true;audioSource.clip=Groove();}
                if(Active)audioSource.Play();else audioSource.Stop();break;
            case Action.Gravity:
                if(Active){Release();break;}Active=true;activeUntil=Time.time+6;
                foreach(var collider in Physics.OverlapSphere(transform.position+Vector3.up,4.5f,~0,QueryTriggerInteraction.Ignore))
                {
                    var body=collider.attachedRigidbody;if(!body||body.isKinematic||affected.Contains(body))continue;
                    affected.Add(body);previousGravity[body]=body.useGravity;body.useGravity=false;
                }break;
            case Action.Treats:
                Active=true;activeUntil=Time.time+2;
                foreach(var actor in FindObjectsByType<Final_SlimePhysics>(FindObjectsSortMode.None))if(Vector3.Distance(actor.transform.position,transform.position)<7)actor.Celebrate(transform.position);
                if(capsulePrefab)for(int i=0;i<5;i++)
                {
                    var capsule=Instantiate(capsulePrefab,transform.position+Vector3.up*1.3f,Random.rotation);capsule.SetActive(true);
                    var body=capsule.GetComponent<Rigidbody>();body.AddForce(new Vector3(Mathf.Sin(i*1.256f)*1.6f,3,Mathf.Cos(i*1.256f)*1.6f),ForceMode.VelocityChange);Destroy(capsule,12);
                }break;
            case Action.Prism:
                Active=!Active;
                if(accent)accent.color=Color.HSVToRGB(Mathf.Repeat(Activations*.17f,1),.65f,1);
                break;
        }
        if(particles)particles.Play();
    }
    void Update()
    {
        if(Active&&action!=Action.Dance&&action!=Action.Prism&&Time.time>=activeUntil)Release();
        if(movingPart)movingPart.Rotate(0,Time.deltaTime*(Active?50:12),0,Space.Self);
        if(accent)accent.intensity=(Active?3:1.3f)*(1+.12f*Mathf.Sin(Time.time*2));
    }
    void FixedUpdate()
    {
        if(!Active||action!=Action.Gravity)return;
        for(int i=affected.Count-1;i>=0;i--)
        {
            var body=affected[i];if(!body)continue;
            float target=transform.position.y+1.9f+Mathf.Sin(Time.time+i)*.35f;
            var velocity=body.linearVelocity;float lift=(target-body.position.y)*5-velocity.y*2;
            body.AddForce(Vector3.up*lift,ForceMode.Acceleration);
        }
    }
    void Release(){foreach(var pair in previousGravity)if(pair.Key)pair.Key.useGravity=pair.Value;affected.Clear();previousGravity.Clear();Active=false;}
    void OnDisable(){Release();}
    static AudioClip Groove()
    {
        const int rate=22050;const float duration=8;var data=new float[(int)(rate*duration)];
        float[] notes={65.406f,65.406f,77.782f,87.307f,65.406f,97.999f,87.307f,77.782f};
        for(int i=0;i<data.Length;i++)
        {
            float t=(float)i/rate,beat=Mathf.Repeat(t,.5f),hat=Mathf.Repeat(t,.25f),bass=notes[(int)(t*2)%8];
            float envelope=Mathf.Exp(-beat*12),kick=Mathf.Sin(2*Mathf.PI*(45*beat+4*(1-Mathf.Exp(-beat*25))))*Mathf.Exp(-beat*24);
            float synth=(Mathf.Sin(2*Mathf.PI*bass*t)+.18f*Mathf.Sin(4*Mathf.PI*bass*t))*envelope;
            float percussion=(Mathf.Sin(i*1.673f)*Mathf.Sin(i*2.431f))*Mathf.Exp(-hat*95)*.13f;
            data[i]=(synth*.22f+kick*.2f+percussion)*Mathf.Min(1,t*5)*Mathf.Min(1,(duration-t)*5);
        }
        var clip=AudioClip.Create("Orbital groove",data.Length,1,rate,false);clip.SetData(data,0);return clip;
    }
}
