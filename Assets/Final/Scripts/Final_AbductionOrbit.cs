using UnityEngine;

// 빔 안에서 중력이 약해진 물체: 천천히 공전하며 상승했다가 다음 주기로 이어진다.
public class Final_AbductionOrbit : MonoBehaviour
{
    [Min(.1f)] public float radius = .8f;
    [Min(.1f)] public float ceiling = 6;
    public float baseHeight = .8f;
    public float orbitSpeed = .5f;
    public float riseSpeed = .12f;
    public float phase;
    public Vector3 orbitCenter;
    public Vector3 spin = new Vector3(17,29,13);
    Vector3 origin; Quaternion rotation;
    void OnEnable(){origin=transform.localPosition;rotation=transform.localRotation;}
    void Update()
    {
        float a=Time.time*orbitSpeed+phase;
        // 왕복 사인 경로로 위아래 움직임을 연속으로 유지한다.
        float rise=.5f+.5f*Mathf.Sin(Time.time*riseSpeed+phase);
        float r=radius*(1-.35f*rise);
        transform.localPosition=orbitCenter+new Vector3(Mathf.Cos(a)*r,baseHeight+rise*ceiling,Mathf.Sin(a)*r);
        transform.localRotation=rotation*Quaternion.Euler(spin*Time.time);
    }
    void OnDisable(){transform.localPosition=origin;transform.localRotation=rotation;}
}
