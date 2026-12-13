using UnityEngine;

// 보이는 발광체의 밝기를 실제 Light의 실내 전환·호흡 효과에 맞춘다.
public class Final_DiamondLamp : MonoBehaviour
{
    public Light source;
    public Renderer crystal;
    float nominalIntensity;
    MaterialPropertyBlock properties;
    void OnEnable()
    {
        if(!source)source=GetComponent<Light>();
        nominalIntensity=source?Mathf.Max(.01f,source.intensity):1;
        properties=new MaterialPropertyBlock();
    }
    void LateUpdate()
    {
        if(!source||!crystal)return;
        crystal.GetPropertyBlock(properties);
        properties.SetFloat("_GlowStrength",source.enabled?Mathf.Clamp(source.intensity/nominalIntensity,0,2)*1.1f:0);
        crystal.SetPropertyBlock(properties);
    }
    void OnDisable(){if(crystal)crystal.SetPropertyBlock(null);}
}
