using UnityEngine;

// Baked Reflection Probe가 실행 중 이동을 갱신하지 못하는 것을 비교할 물체.
public class S25_MovingBall : MonoBehaviour
{
    public float amplitude = 1.4f;
    public float speed = 0.8f;
    Vector3 origin;

    void OnEnable() { origin = transform.localPosition; }

    void Update()
    {
        transform.localPosition = origin + Vector3.right * (Mathf.Sin(Time.time * speed) * amplitude);
    }
}
