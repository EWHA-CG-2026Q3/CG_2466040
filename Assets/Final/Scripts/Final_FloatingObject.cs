using UnityEngine;

public class Final_FloatingObject : MonoBehaviour
{
    public float amplitude = .08f;
    public float frequency = .65f;
    public float rotationSpeed = 12;
    public float phase;
    [Header("공중 이동 범위 (0이면 제자리 부유)")]
    public Vector3 travelRadius;
    public float travelSpeed = .45f;
    public float tilt = 0;
    Vector3 origin; Quaternion rotation;
    void OnEnable() { origin=transform.localPosition; rotation=transform.localRotation; }
    void Update()
    {
        float t=Time.time*travelSpeed+phase;
        Vector3 travel=new Vector3(Mathf.Sin(t)*travelRadius.x,
            Mathf.Sin(t*.73f)*travelRadius.y,Mathf.Sin(t*.83f+phase)*travelRadius.z);
        transform.localPosition=origin+travel+Vector3.up*(Mathf.Sin(Time.time*frequency+phase)*amplitude);
        transform.localRotation=rotation*Quaternion.Euler(Mathf.Sin(t)*tilt,Time.time*rotationSpeed,Mathf.Cos(t*.7f)*tilt);
    }
    void OnDisable() { transform.localPosition=origin;transform.localRotation=rotation; }
}
