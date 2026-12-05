using System.Collections.Generic;
using UnityEngine;

// 원형 단면을 회전시킨 접시형 UFO. 몸체, 돔, 엔진 띠는 각각 다른 재질을 쓴다.
[ExecuteAlways, RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class Final_UFOMesh : MonoBehaviour
{
    [Range(24,128)] public int segments=96;
    [Min(.5f)] public float radius=3.5f;
    [Min(.1f)] public float thickness=.8f;
    Mesh generated;
    void OnEnable(){Rebuild();}
    void OnValidate(){Rebuild();}
    public void Rebuild()
    {
        int n=Mathf.Clamp(segments,24,128);
        // X=원판 반지름 비율, Y=높이. 아래 중심에서 위 돔까지 이어진 회전 단면.
        Vector2[] profile={new Vector2(0,-.28f),new Vector2(.23f,-.32f),new Vector2(.7f,-.22f),
            new Vector2(.98f,-.05f),new Vector2(1,.04f),new Vector2(.96f,.14f),new Vector2(.48f,.38f),
            new Vector2(.38f,.6f),new Vector2(.28f,.9f),new Vector2(.13f,1.08f),new Vector2(0,1.12f)};
        var vertices=new List<Vector3>();var uv=new List<Vector2>();var tris=new[]{new List<int>(),new List<int>(),new List<int>()};
        for(int j=0;j<profile.Length-1;j++)
        {
            int start=vertices.Count;
            for(int i=0;i<=n;i++)
            {
                float a=(float)i/n*Mathf.PI*2;
                for(int k=0;k<2;k++)
                {var p=profile[j+k];vertices.Add(new Vector3(Mathf.Cos(a)*radius*p.x,p.y*thickness,Mathf.Sin(a)*radius*p.x));uv.Add(new Vector2((float)i/n,(j+k)/(float)(profile.Length-1)));}
            }
            int material=j>=6?1:(j==3?2:0);
            for(int i=0;i<n;i++)
            {int k=start+i*2;tris[material].AddRange(new[]{k,k+1,k+2,k+2,k+1,k+3});}
        }
        if(!generated){generated=new Mesh{name="UFO_RevolvedSaucer"};generated.hideFlags=HideFlags.DontSave;}
        generated.Clear();generated.SetVertices(vertices);generated.SetUVs(0,uv);generated.subMeshCount=3;
        for(int i=0;i<3;i++)generated.SetTriangles(tris[i],i);
        generated.RecalculateNormals();generated.RecalculateTangents();generated.RecalculateBounds();GetComponent<MeshFilter>().sharedMesh=generated;
    }
    void OnDestroy(){if(generated){if(Application.isPlaying)Destroy(generated);else DestroyImmediate(generated);}}
}
