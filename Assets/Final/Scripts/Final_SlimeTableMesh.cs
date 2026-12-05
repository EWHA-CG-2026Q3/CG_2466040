using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways,RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class Final_SlimeTableMesh:MonoBehaviour
{
    [Range(24,96)]public int segments=64;
    public Vector2 radius=new Vector2(.75f,1.25f);
    public float dripLength=.23f;
    Mesh mesh;
    void OnEnable(){Rebuild();}void OnValidate(){Rebuild();}
    public void Rebuild()
    {
        int n=Mathf.Clamp(segments,24,96);var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();
        float[] r={0,.7f,1,1,.8f,0};float[] y={.06f,.06f,.025f,-.07f,-.1f,-.1f};
        for(int j=0;j<r.Length;j++)for(int i=0;i<=n;i++)
        {
            float a=i*Mathf.PI*2/n;float edge=1+.035f*Mathf.Sin(a*7)+.025f*Mathf.Cos(a*3);
            float drip=j==3?dripLength*Mathf.Pow(Mathf.Max(0,Mathf.Sin(a*5+.4f)),14):0;
            v.Add(new Vector3(Mathf.Cos(a)*r[j]*radius.x*edge,y[j]-drip,Mathf.Sin(a)*r[j]*radius.y*edge));uv.Add(new Vector2((float)i/n,j/(float)(r.Length-1)));
        }
        for(int j=0;j<r.Length-1;j++)for(int i=0;i<n;i++){int k=j*(n+1)+i,b=k+n+1;t.AddRange(new[]{k,k+1,b,k+1,b+1,b});}
        if(!mesh){mesh=new Mesh{name="Slime table with dripping edge"};mesh.hideFlags=HideFlags.DontSave;}
        mesh.Clear();mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();GetComponent<MeshFilter>().sharedMesh=mesh;
    }
    void OnDestroy(){if(mesh){if(Application.isPlaying)Destroy(mesh);else DestroyImmediate(mesh);}}
}
