using UnityEngine;

public class Final_HologramProjector:MonoBehaviour
{
    public Transform projection;
    public Light projectorLight;
    public float floatHeight=.025f, floatSpeed=1.2f;
    Vector3 origin;
    Quaternion originalRotation;
    Camera view;
    bool initialized;
    void OnEnable()
    {
        initialized=projection;
        if(!projection)return;
        origin=projection.localPosition;originalRotation=projection.localRotation;
        view=Camera.main;
    }
    void LateUpdate()
    {
        if(!initialized||!projection)return;
        projection.localPosition=origin+Vector3.up*(Mathf.Sin(Time.time*floatSpeed)*floatHeight);
        if(!view)view=Camera.main;
        if(view)
        {
            // 얼굴의 -Z 쪽이 관람자를 향하게 한다. 빔과 ProBuilder 본체는 고정한다.
            Vector3 away=projection.position-view.transform.position;away.y=0;
            if(away.sqrMagnitude>.001f)projection.rotation=Quaternion.LookRotation(away,Vector3.up);
        }
        if(projectorLight)projectorLight.intensity=.65f*(1+.08f*Mathf.Sin(Time.time*1.2f));
    }
    void OnDisable()
    {
        if(initialized&&projection){projection.localPosition=origin;projection.localRotation=originalRotation;}
        initialized=false;
    }
}
