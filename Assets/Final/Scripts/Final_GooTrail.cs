using System.Collections.Generic;
using UnityEngine;

// 바닥에 투영한 이동 경로를 얇은 점액 띠로 만든다. 각 구간은 5초 뒤 사라진다.
public class Final_GooTrail : MonoBehaviour
{
    public Material material;
    public Color color=Color.green;
    public float lifetime=5,fadeDuration=1.6f,width=.45f,glow=.15f;
    public bool rainbow;
    struct Sample {public Vector3 p;public float t;public Color color;}
    readonly List<Sample> samples=new List<Sample>();
    readonly List<Vector3> vertices=new List<Vector3>();
    readonly List<Vector2> uv=new List<Vector2>();
    readonly List<Color> colors=new List<Color>();
    readonly List<int> triangles=new List<int>();
    Mesh mesh;GameObject trail;float nextSample;
    public int sampleCount=>samples.Count;
    public float oldestAge=>samples.Count>0?Time.time-samples[0].t:0;
    void Start()
    {
        trail=new GameObject("GooTrail_"+name);mesh=new Mesh{name="Fading slime trail"};mesh.MarkDynamic();
        trail.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=trail.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var properties=new MaterialPropertyBlock();properties.SetFloat("_Glow",glow);renderer.SetPropertyBlock(properties);
    }
    void LateUpdate()
    {
        if(mesh==null)return;
        while(samples.Count>0&&Time.time-samples[0].t>=lifetime)samples.RemoveAt(0);
        if(Time.time>=nextSample&&Physics.Raycast(transform.position+Vector3.up*.3f,Vector3.down,out var hit,6,~(1<<2),QueryTriggerInteraction.Ignore)&&hit.normal.y>.65f)
        {
            Vector3 p=hit.point+hit.normal*.018f;
            if(samples.Count==0||Vector3.Distance(p,samples[samples.Count-1].p)>.13f)
                samples.Add(new Sample{p=p,t=Time.time,color=rainbow?Color.HSVToRGB(Mathf.Repeat(Time.time*.13f,.999f),.8f,1):color});
            nextSample=Time.time+.075f;
        }
        vertices.Clear();uv.Clear();colors.Clear();triangles.Clear();
        for(int i=0;i<samples.Count;i++)
        {
            var s=samples[i];Vector3 along=i==samples.Count-1?(i>0?s.p-samples[i-1].p:Vector3.forward):samples[i+1].p-s.p;along.y=0;
            if(along.sqrMagnitude<.00001f)along=Vector3.forward;
            Vector3 right=Vector3.Cross(Vector3.up,along).normalized;
            float w=width*(1+.14f*Mathf.Sin(i*2.3f));float alpha=Mathf.Clamp01((lifetime-(Time.time-s.t))/Mathf.Max(.01f,fadeDuration));
            for(int j=0;j<5;j++)
            {
                float across=(j-2)*.5f;vertices.Add(s.p+right*across*w*.5f+Vector3.up*(1-Mathf.Abs(across))*.009f);
                uv.Add(new Vector2(i*.35f,(across+1)*.5f));var c=s.color;c.a=alpha;colors.Add(c);
            }
            if(i==0)continue;
            for(int j=0;j<4;j++){int a=(i-1)*5+j,b=i*5+j;triangles.AddRange(new[]{a,b,a+1,a+1,b,b+1});}
        }
        mesh.Clear();mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetColors(colors);mesh.SetTriangles(triangles,0);mesh.RecalculateBounds();
    }
    void OnDestroy(){if(trail)Destroy(trail);if(mesh)Destroy(mesh);}
}
