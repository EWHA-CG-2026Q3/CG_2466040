using System.Collections.Generic;
using UnityEngine;

// Crystal 3: 서로 어긋난 별 단면을 층별로 연결. 면마다 정점과 UV를 따로 만든다.
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_StarCoreMesh : MonoBehaviour
{
    [Range(3, 12)] public int points = 5;
    [Range(2, 8)] public int tiers = 4;
    [Min(.05f)] public float radius = .25f;
    [Min(.1f)] public float height = .65f;
    [Range(.2f, .9f)] public float innerRadius = .52f;
    [Range(0, 60)] public float twist = 24;
    Mesh generated;
    void OnEnable() { Rebuild(); }
    void OnValidate() { Rebuild(); }
    public void Rebuild()
    {
        int n = Mathf.Clamp(points, 3, 12) * 2, rows = Mathf.Clamp(tiers, 2, 8);
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
        Vector3 Point(int row, int i)
        {
            float t = (float)row / rows;
            float a = 2 * Mathf.PI * i / n + t * twist * Mathf.Deg2Rad;
            float r = radius * (i % 2 == 0 ? 1 : innerRadius) * Mathf.Lerp(1, .4f, t);
            r *= 1 + .17f * Mathf.Sin(t * Mathf.PI * 2);
            return new Vector3(Mathf.Cos(a) * r, t * height, Mathf.Sin(a) * r);
        }
        void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int k = v.Count; v.AddRange(new[] { a, b, c, d });
            uv.AddRange(new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up });
            tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
        }
        for (int j = 0; j < rows; j++) for (int i = 0; i < n; i++)
            Face(Point(j,i), Point(j+1,i), Point(j+1,(i+1)%n), Point(j,(i+1)%n));
        for (int i = 0; i < n; i++)
        {
            int k = v.Count;
            v.AddRange(new[] { Vector3.zero, Point(0,i), Point(0,(i+1)%n),
                Vector3.up*height, Point(rows,(i+1)%n), Point(rows,i) });
            uv.AddRange(new[] { Vector2.one*.5f,Vector2.zero,Vector2.right,Vector2.one*.5f,Vector2.right,Vector2.zero });
            for(int a=0;a<6;a++) tri.Add(k+a);
        }
        if (!generated) { generated = new Mesh { name = "Crystal3_SplitFaces_UV" }; generated.hideFlags = HideFlags.DontSave; }
        generated.Clear(); generated.SetVertices(v); generated.SetUVs(0, uv); generated.SetTriangles(tri,0);
        generated.RecalculateNormals(); generated.RecalculateTangents(); generated.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = generated;
    }
    void OnDestroy() { if (generated) { if(Application.isPlaying) Destroy(generated); else DestroyImmediate(generated); } }
}
