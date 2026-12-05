using UnityEngine;

// 이 장면을 실행하는 동안만 실시간 반사를 활성화한다.
[RequireComponent(typeof(ReflectionProbe))]
public class Final_SlimeReflection : MonoBehaviour
{
    bool previousSetting;
    bool changed;
    void OnEnable()
    {
        if(!Application.isPlaying)return;
        previousSetting=QualitySettings.realtimeReflectionProbes;
        QualitySettings.realtimeReflectionProbes=true;
        changed=true;
    }
    void OnDisable()
    {
        if(changed)QualitySettings.realtimeReflectionProbes=previousSetting;
        changed=false;
    }
}
