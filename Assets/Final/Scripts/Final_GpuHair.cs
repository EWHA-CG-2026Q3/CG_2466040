using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways,DefaultExecutionOrder(40)]
public class Final_GpuHair:MonoBehaviour
{
    public ComputeShader simulation;
    public Material strandMaterial;
    [Range(1024,8192)]public int strands=4096;
    const int Followers=32;
    [Range(16,64)]public int nodes=40;
    public enum HairStyle{ShortCrop,LongSilk,Curly,WavyBob}
    [Range(.12f,1.5f)]public float length=.65f;
    public HairStyle style;
    public float seed;
    ComputeBuffer positions,guidePositions,guidePrevious,rest;
    ComputeShader solver;
    Material drawMaterial;
    int initialize,simulate,transport,expand;
    Matrix4x4 previousWorldToLocal;
    float accumulated;
    public int GuideCount=>(strands+Followers-1)/Followers;
    Vector3 lastPosition,lastVelocity;
    bool initialized;
    public bool Ready=>initialized;
    public ComputeBuffer PositionBuffer=>positions;
    public int ParticleCount=>strands*nodes;
    void OnEnable(){Initialize();}
    public void Initialize()
    {
        Release();
        if(!simulation||!strandMaterial||!SystemInfo.supportsComputeShaders)return;
        var surface=GetComponent<Final_SlimeSurface>();if(!surface)return;
        solver=Instantiate(simulation);solver.hideFlags=HideFlags.HideAndDontSave;
        drawMaterial=new Material(strandMaterial){hideFlags=HideFlags.HideAndDontSave};
        var roots=new Vector4[ParticleCount];var random=new System.Random(Mathf.RoundToInt(seed*1000)+47);
        for(int s=0;s<strands;s++)
        {
            float u=(float)random.NextDouble(),v=(float)random.NextDouble();
            int bundle=s/Followers,columns=16,rows=(GuideCount+columns-1)/columns;
            int curlBundle=bundle;
            // Stratified scalp coverage; adjacent fibers in each cell share a guide.
            if(style==HairStyle.Curly)
            {
                u=((bundle%columns)+.5f+(u-.5f)*.23f)/columns;
                v=((bundle/columns)+.5f+(v-.5f)*.32f)/rows;
            }
            else {u=((bundle%columns)+u)/columns;v=((bundle/columns)+v)/rows;}
            float angle=u*Mathf.PI*2;
            float elevation=Mathf.Lerp(.74f,.998f,Mathf.Sqrt(v));
            bool fringe=Mathf.Sin(angle)<-.35f;
            if(fringe)elevation=Mathf.Lerp(.91f,.999f,v);
            float r=surface.radius*Mathf.Sqrt(1-elevation*elevation)*(1.02f+.12f*Mathf.Sin(elevation*Mathf.PI));
            Vector3 radial=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
            Vector3 root=radial*r+new Vector3(.075f*elevation*elevation,surface.height*elevation,0);
            Vector3 across=new Vector3(-radial.z,0,radial.x);
            float variation=Mathf.Lerp(.87f,1.12f,(float)random.NextDouble());
            if(style==HairStyle.Curly)variation=.98f+.05f*Mathf.Sin(curlBundle*2.17f)+(variation-1)*.025f;
            float strandLength=length*variation;
            for(int j=0;j<nodes;j++)
            {
                float t=(float)j/(nodes-1);
                Vector3 p=root;
                switch(style)
                {
                    case HairStyle.ShortCrop:
                        // Dense short crop; upright crown and a swept, compact fringe.
                        p+=(radial*.65f+Vector3.up*.85f+Vector3.forward*.35f)*strandLength*t;
                        p+=across*Mathf.Sin(t*2+u*8)*.018f*t;
                        break;
                    case HairStyle.LongSilk:
                    {
                        float drop=fringe?.12f:Mathf.Min(strandLength,root.y-.09f);
                        p+=radial*(Mathf.Sin(t*Mathf.PI*.57f)*(fringe?.12f:.30f));
                        p+=Vector3.forward*(fringe?0:.13f*t);
                        p.y+=.07f*Mathf.Sin(t*Mathf.PI)-drop*t*t;
                        p+=across*Mathf.Sin(t*4+u*4)*.014f*t;
                        break;
                    }
                    case HairStyle.Curly:
                    {
                        // Coil bundles share a curl phase so the silhouette reads as ringlets.
                        float coil=t*Mathf.PI*2*2.6f+curlBundle*1.73f;
                        float envelope=Mathf.Sin(Mathf.Min(1,t*3)*Mathf.PI*.5f);
                        float curlRadius=(.055f+.008f*(curlBundle%3))*envelope;
                        p+=radial*(t*.42f+Mathf.Cos(coil)*curlRadius);
                        p+=across*Mathf.Sin(coil)*curlRadius;
                        float drop=fringe?.06f:strandLength*.44f;
                        p.y+=Mathf.Sin(t*Mathf.PI)*.14f-drop*t;
                        break;
                    }
                    default:
                    {
                        float drop=fringe?.08f:strandLength*.73f;
                        p+=radial*(Mathf.Sin(t*Mathf.PI*.65f)*.23f);
                        p+=across*Mathf.Sin(t*8+Mathf.Floor(u*12)*.8f)*.06f*t;
                        p.y+=.09f*Mathf.Sin(t*Mathf.PI)-drop*t*t;
                        break;
                    }
                }
                p+=radial*.012f;
                // Groom the rest curve around the actual body profile, avoiding scalp compression.
                if(p.y>=0&&p.y<surface.height)
                {
                    float h=p.y/surface.height,lean=.075f*h*h;
                    float boundary=surface.radius*Mathf.Sqrt(1-h*h)*(1.02f+.12f*Mathf.Sin(h*Mathf.PI))+.016f;
                    var q=new Vector2(p.x-lean,p.z);
                    if(q.magnitude<boundary){q=q.normalized*boundary;p.x=q.x+lean;p.z=q.y;}
                }
                roots[s*nodes+j]=new Vector4(p.x,p.y,p.z,1);
            }
        }
        positions=new ComputeBuffer(ParticleCount,16);guidePositions=new ComputeBuffer(GuideCount*nodes,16);guidePrevious=new ComputeBuffer(GuideCount*nodes,16);rest=new ComputeBuffer(ParticleCount,16);rest.SetData(roots);
        initialize=solver.FindKernel("Initialize");simulate=solver.FindKernel("Simulate");transport=solver.FindKernel("Transport");expand=solver.FindKernel("Expand");
        foreach(int kernel in new[]{initialize,simulate,transport,expand})
        {
            solver.SetBuffer(kernel,"_Positions",positions);solver.SetBuffer(kernel,"_GuidePositions",guidePositions);solver.SetBuffer(kernel,"_GuidePrevious",guidePrevious);solver.SetBuffer(kernel,"_Rest",rest);
        }
        solver.SetInt("_Nodes",nodes);solver.SetInt("_Strands",strands);solver.SetInt("_Followers",Followers);solver.SetInt("_GuideCount",GuideCount);
        solver.SetFloat("_Radius",surface.radius);solver.SetFloat("_Height",surface.height);
        solver.SetFloat("_Stiffness",style==HairStyle.ShortCrop?20:style==HairStyle.Curly?13:8);
        solver.SetFloat("_ShapeRetention",style==HairStyle.Curly?.4f:style==HairStyle.ShortCrop?.32f:style==HairStyle.WavyBob?.19f:.16f);
        Matrices();solver.Dispatch(initialize,(strands+63)/64,1,1);
        drawMaterial.SetBuffer("_Positions",positions);drawMaterial.SetInt("_Nodes",nodes);
        lastPosition=transform.position;lastVelocity=Vector3.zero;previousWorldToLocal=transform.worldToLocalMatrix;accumulated=0;initialized=true;
    }
    void Matrices(){solver.SetMatrix("_LocalToWorld",transform.localToWorldMatrix);solver.SetMatrix("_WorldToLocal",transform.worldToLocalMatrix);}
    public void StepSimulation(float deltaTime,float time)
    {
        if(!initialized)return;
        float dt=Mathf.Clamp(deltaTime,.001f,.05f);
        Vector3 velocity=(transform.position-lastPosition)/dt;
        Vector3 acceleration=Vector3.ClampMagnitude((velocity-lastVelocity)/dt,18);lastPosition=transform.position;lastVelocity=Vector3.Lerp(lastVelocity,velocity,.25f);
        Matrices();solver.SetFloat("_TimeValue",time);
        if(velocity.magnitude>80)solver.Dispatch(initialize,(strands+63)/64,1,1);
        else
        {
            solver.SetMatrix("_FrameMotion",transform.localToWorldMatrix*previousWorldToLocal);
            solver.Dispatch(transport,(GuideCount+63)/64,1,1);
        }
        previousWorldToLocal=transform.worldToLocalMatrix;
        solver.SetFloat("_DeltaTime",1f/120);solver.SetVector("_ExternalForce",-acceleration*.065f);
        accumulated=Mathf.Min(accumulated+dt,.05f);
        while(accumulated>=1f/120){solver.Dispatch(simulate,(GuideCount+63)/64,1,1);accumulated-=1f/120;}
        solver.Dispatch(expand,(strands+63)/64,1,1);
    }
    void LateUpdate()
    {
        if(!initialized)return;
        StepSimulation(Application.isPlaying?Time.deltaTime:1f/60,Application.isPlaying?Time.time:Time.realtimeSinceStartup);
        Graphics.DrawProcedural(drawMaterial,new Bounds(transform.position+Vector3.up*.7f,Vector3.one*6),MeshTopology.Triangles,(nodes-1)*6,strands,null,null,ShadowCastingMode.Off,true,gameObject.layer);
    }
    void Release()
    {
        initialized=false;positions?.Release();guidePositions?.Release();guidePrevious?.Release();rest?.Release();positions=guidePositions=guidePrevious=rest=null;
        if(drawMaterial){if(Application.isPlaying)Destroy(drawMaterial);else DestroyImmediate(drawMaterial);}
        if(solver){if(Application.isPlaying)Destroy(solver);else DestroyImmediate(solver);}
    }
    void OnDisable(){Release();}void OnDestroy(){Release();}
}
