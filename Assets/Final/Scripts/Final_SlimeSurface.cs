using UnityEngine;

// 회전 곡면의 반지름을 높이·각도·시간으로 변형해 몸통, 치맛자락, 흐르는 Goo를 만든다.
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_SlimeSurface : MonoBehaviour
{
    public bool puddle;
    [Range(16,96)] public int radialSegments = 64;
    [Range(8,48)] public int heightSegments = 32;
    [Min(.05f)] public float radius = .65f;
    [Min(.01f)] public float height = 1.25f;
    [Range(2,9)] public int lobes = 5;
    [Range(0,.25f)] public float wobble = .07f;
    Mesh generated;
    Vector3[] vertices; Vector2[] uv; int[] triangles;
    int previousN, previousM;
    void OnEnable() { Rebuild(); }
    void OnValidate() { Rebuild(); }
    void Update() { if (Application.isPlaying) UpdateSurface(Time.time); }
    public void Rebuild()
    {
        int n=Mathf.Clamp(radialSegments,16,96), m=Mathf.Clamp(heightSegments,8,48);
        previousN=n; previousM=m;
        vertices=new Vector3[(n+1)*(m+1)]; uv=new Vector2[vertices.Length]; triangles=new int[n*m*6];
        int k=0;
        for(int j=0;j<=m;j++) for(int i=0;i<=n;i++) uv[j*(n+1)+i]=new Vector2((float)i/n,(float)j/m);
        for(int j=0;j<m;j++) for(int i=0;i<n;i++)
        { int a=j*(n+1)+i,b=a+n+1; triangles[k++]=a;triangles[k++]=b;triangles[k++]=a+1;
          triangles[k++]=a+1;triangles[k++]=b;triangles[k++]=b+1; }
        if(puddle) for(int i=0;i<triangles.Length;i+=3) { int a=triangles[i];triangles[i]=triangles[i+2];triangles[i+2]=a; }
        if(!generated) { generated=new Mesh {name=puddle?"AlienGoo_CurvedSurface":"SlimeMonster_DeformedSurface"};generated.hideFlags=HideFlags.DontSave; }
        generated.Clear(); UpdateSurface(0); generated.uv=uv;generated.triangles=triangles;
        generated.RecalculateNormals();generated.RecalculateTangents();
        GetComponent<MeshFilter>().sharedMesh=generated;
    }
    void UpdateSurface(float time)
    {
        if(!generated || vertices==null) return;
        int n=previousN,m=previousM;
        for(int j=0;j<=m;j++) for(int i=0;i<=n;i++)
        {
            float t=(float)j/m, a=2*Mathf.PI*i/n;
            float r,y;
            if(puddle)
            {
                r=radius*t*(1+.15f*Mathf.Sin(lobes*a+.6f)+.08f*Mathf.Cos(3*a));
                y=height*Mathf.Pow(1-t*t,.6f)*(1+.15f*Mathf.Sin(a*3-time*1.2f)*t);
            }
            else
            {
                float profile=Mathf.Sqrt(Mathf.Max(0,1-t*t))*(.9f+.22f*Mathf.Sin(t*Mathf.PI));
                r=radius*profile*(1+.17f*Mathf.Cos(lobes*a)*Mathf.Pow(1-t,3)
                    +wobble*Mathf.Sin(a*3+time*1.5f+t*6)*Mathf.Sin(t*Mathf.PI));
                y=height*t;
            }
            vertices[j*(n+1)+i]=new Vector3(r*Mathf.Cos(a)+(!puddle?.13f*t*t:0),y,r*Mathf.Sin(a));
        }
        generated.vertices=vertices;generated.RecalculateNormals();generated.RecalculateTangents();generated.RecalculateBounds();
    }
    void OnDestroy() { if(generated) { if(Application.isPlaying) Destroy(generated); else DestroyImmediate(generated); } }
}
