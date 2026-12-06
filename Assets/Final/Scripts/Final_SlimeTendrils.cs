using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways,RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class Final_SlimeTendrils:MonoBehaviour
{
    public bool antennae=true;
    [Range(.3f,1.5f)] public float reach=1;
    public float phase;
    Mesh mesh;
    readonly List<Vector3> normals=new List<Vector3>();
    float nextUpdate;
    readonly List<Vector3> vertices=new List<Vector3>();readonly List<int> triangles=new List<int>();readonly List<Vector2> uv=new List<Vector2>();
    void OnEnable(){Rebuild(0);}void Update(){if(Application.isPlaying&&Time.time>=nextUpdate){Rebuild(Time.time);nextUpdate=Time.time+1f/30;}}
    void Rebuild(float time)
    {
        if(!mesh){mesh=new Mesh{name="Waving slime tendrils"};mesh.hideFlags=HideFlags.DontSave;mesh.MarkDynamic();GetComponent<MeshFilter>().sharedMesh=mesh;}
        vertices.Clear();normals.Clear();int count=antennae?4:2,steps=28,sides=16;bool topology=triangles.Count!=count*steps*sides*6;
        if(topology)triangles.Clear();
        if(topology)uv.Clear();
        for(int arm=0;arm<count;arm++)
        {
            float sign=arm%2==0?-1:1;bool high=arm>=2;float wave=Mathf.Sin(time*1.6f+phase+arm*.9f);
            Vector3 a=new Vector3(sign*(high?.23f:.4f),high?.95f:.49f,high?-.02f:-.04f);
            Vector3 b=a+new Vector3(sign*.25f,.24f,-.08f);
            Vector3 d=new Vector3(sign*(high?.5f:1.0f)*reach,(high?1.6f:.75f)+wave*.16f,-.28f-Mathf.Cos(time+arm)*.12f);
            Vector3 c=d+new Vector3(-sign*.18f,.25f,-.06f);int start=vertices.Count;
            for(int j=0;j<=steps;j++)
            {
                float v=(float)j/steps,t=Mathf.Sin(v*Mathf.PI*.5f),s=1-t;Vector3 p=s*s*s*a+3*s*s*t*b+3*s*t*t*c+t*t*t*d;
                Vector3 tangent=(3*s*s*(b-a)+6*s*t*(c-b)+3*t*t*(d-c)).normalized;
                Vector3 right=Vector3.Cross(tangent,Vector3.forward).normalized;Vector3 up=Vector3.Cross(right,tangent).normalized;
                float radius=(high?.05f:.095f)*Mathf.Sqrt(Mathf.Max(0,1-t*t));
                for(int k=0;k<=sides;k++){float angle=k*Mathf.PI*2/sides;Vector3 radial=right*Mathf.Cos(angle)+up*Mathf.Sin(angle);vertices.Add(p+radial*radius);
                    float slope=(high?.05f:.095f)*t/Mathf.Max(.001f,Mathf.Sqrt(1-t*t));
                    float length=(3*s*s*(b-a)+6*s*t*(c-b)+3*t*t*(d-c)).magnitude;
                    normals.Add((radial+tangent*slope/Mathf.Max(.01f,length)).normalized);
                    if(topology)uv.Add(new Vector2((float)k/sides,t));}
            }
            if(topology)for(int j=0;j<steps;j++)for(int k=0;k<sides;k++){int x=start+j*(sides+1)+k,y=x+sides+1;triangles.AddRange(new[]{x,y,x+1,x+1,y,y+1});}
        }
        mesh.SetVertices(vertices);mesh.SetNormals(normals);if(topology){mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);}mesh.RecalculateBounds();
    }
    void OnDestroy(){if(mesh){if(Application.isPlaying)Destroy(mesh);else DestroyImmediate(mesh);}}
}
