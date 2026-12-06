using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_SlimeSurface : MonoBehaviour
{
    public bool puddle;
    [Range(16,128)] public int radialSegments = 80;
    [Range(8,64)] public int heightSegments = 48;
    [Min(.05f)] public float radius = .65f;
    [Min(.01f)] public float height = 1.25f;
    [Range(2,9)] public int lobes = 5;
    [Range(0,.25f)] public float wobble = .035f;
    public float phase;
    Mesh generated;
    Vector3[] vertices, normals;
    Vector4[] tangents;
    Vector2[] uv;
    int[] triangles;
    int n,m;
    float nextUpdate, lastTime;
    Camera viewCamera;
    void OnEnable() { Rebuild(); }
    void OnValidate() { Rebuild(); }
    void Update()
    {
        if(!Application.isPlaying)return;
        if(Time.time<nextUpdate)return;
        if(!viewCamera)viewCamera=Camera.main;
        float distance=viewCamera?Vector3.Distance(viewCamera.transform.position,transform.position):0;
        int targetN=distance>26?32:distance>13?56:Mathf.Clamp(radialSegments,16,128);
        int targetM=distance>26?20:distance>13?32:Mathf.Clamp(heightSegments,8,64);
        if(targetN!=n||targetM!=m)Build(targetN,targetM);
        UpdateSurface(Time.time);
        nextUpdate=Time.time+(distance>26?.1f:distance>13?.05f:1f/30);
    }
    public void Rebuild() { Build(Mathf.Clamp(radialSegments,16,128),Mathf.Clamp(heightSegments,8,64)); UpdateSurface(Application.isPlaying?Time.time:0); }
    void Build(int columns,int rows)
    {
        n=columns;m=rows;
        int grid=(n+1)*(m+1), cap=puddle?0:n+2;
        vertices=new Vector3[grid+cap];normals=new Vector3[vertices.Length];tangents=new Vector4[vertices.Length];uv=new Vector2[vertices.Length];
        triangles=new int[n*m*6+(puddle?0:n*3)];int k=0;
        for(int j=0;j<=m;j++)for(int i=0;i<=n;i++)uv[j*(n+1)+i]=new Vector2((float)i/n,(float)j/m);
        for(int j=0;j<m;j++)for(int i=0;i<n;i++)
        {
            int a=j*(n+1)+i,b=a+n+1;
            triangles[k++]=a;triangles[k++]=b;triangles[k++]=a+1;
            triangles[k++]=a+1;triangles[k++]=b;triangles[k++]=b+1;
        }
        if(puddle)for(int i=0;i<k;i+=3){int a=triangles[i];triangles[i]=triangles[i+2];triangles[i+2]=a;}
        else for(int i=0;i<n;i++){triangles[k++]=grid;triangles[k++]=grid+i+1;triangles[k++]=grid+i+2;}
        if(!generated){generated=new Mesh{name=puddle?"Goo smooth surface":"Slime smooth closed surface",hideFlags=HideFlags.DontSave};generated.MarkDynamic();}
        generated.Clear();generated.vertices=vertices;generated.uv=uv;generated.triangles=triangles;
        GetComponent<MeshFilter>().sharedMesh=generated;
    }
    Vector3 Point(float v,float angle,float time)
    {
        float t=puddle?v:Mathf.Sin(v*Mathf.PI*.5f);
        float r,y;
        if(puddle)
        {
            r=radius*t*(1+.12f*Mathf.Sin(lobes*angle+.6f)+.055f*Mathf.Cos(3*angle));
            y=height*Mathf.Pow(Mathf.Max(0,1-t*t),.6f)*(1+.09f*Mathf.Sin(angle*3-time*1.2f)*t);
        }
        else
        {
            // Angular sampling keeps the crown as smooth as the belly, with a restrained scalloped foot.
            float profile=Mathf.Cos(v*Mathf.PI*.5f)*(1.02f+.12f*Mathf.Sin(t*Mathf.PI));
            r=radius*profile*(1+.055f*Mathf.Cos(lobes*angle+phase)*Mathf.Pow(1-t,4)
                +wobble*Mathf.Sin(angle*3+time*1.5f+phase+t*6)*Mathf.Sin(t*Mathf.PI));
            y=height*t;
        }
        return new Vector3(r*Mathf.Cos(angle)+(!puddle?.075f*t*t:0),y,r*Mathf.Sin(angle));
    }
    public Vector3 FrontSurface(float x,float y)
    {
        float v=2/Mathf.PI*Mathf.Asin(Mathf.Clamp01(y/height));
        float lo=Mathf.PI,hi=Mathf.PI*2;
        for(int i=0;i<14;i++){float a=(lo+hi)*.5f;if(Point(v,a,lastTime).x<x)lo=a;else hi=a;}
        return Point(v,(lo+hi)*.5f,lastTime);
    }
    void UpdateSurface(float time)
    {
        if(!generated||vertices==null)return;lastTime=time;
        for(int j=0;j<=m;j++)for(int i=0;i<=n;i++)vertices[j*(n+1)+i]=Point((float)j/m,2*Mathf.PI*i/n,time);
        for(int j=0;j<=m;j++)for(int i=0;i<=n;i++)
        {
            int index=j*(n+1)+i,wrap=i%n;
            Vector3 around=vertices[j*(n+1)+(wrap+1)%n]-vertices[j*(n+1)+(wrap+n-1)%n];
            Vector3 along=vertices[Mathf.Min(j+1,m)*(n+1)+i]-vertices[Mathf.Max(j-1,0)*(n+1)+i];
            Vector3 normal=Vector3.Cross(along,around).normalized;
            if(puddle)normal=-normal;
            if((!puddle&&j==m)||(puddle&&j==0))normal=Vector3.up;
            normals[index]=normal;
            Vector3 tangent=around.sqrMagnitude>.0000001f?around.normalized:new Vector3(-Mathf.Sin(2*Mathf.PI*i/n),0,Mathf.Cos(2*Mathf.PI*i/n));
            tangents[index]=new Vector4(tangent.x,tangent.y,tangent.z,puddle?1:-1);
        }
        if(!puddle)
        {
            int grid=(n+1)*(m+1);vertices[grid]=Vector3.zero;
            for(int i=0;i<=n;i++)vertices[grid+i+1]=vertices[i];
            for(int i=grid;i<vertices.Length;i++){normals[i]=Vector3.down;tangents[i]=new Vector4(1,0,0,1);}
        }
        generated.vertices=vertices;generated.normals=normals;generated.tangents=tangents;generated.RecalculateBounds();
    }
    void OnDestroy() { if(generated) { if(Application.isPlaying) Destroy(generated); else DestroyImmediate(generated); } }
}
