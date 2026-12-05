using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Final_CrypticDisplay:MonoBehaviour
{
    public Texture2D[] pages;
    [Min(3)] public float pageDuration=6;
    public float transition=1.2f,pulsePeriod=3.8f;
    Renderer target;MaterialPropertyBlock properties;
    public int currentPage {get;private set;}
    public float currentBrightness {get;private set;}
    void OnEnable(){target=GetComponent<Renderer>();properties=new MaterialPropertyBlock();}
    void Update()
    {
        if(pages==null||pages.Length==0)return;
        float clock=Time.time/pageDuration;currentPage=Mathf.FloorToInt(clock)%pages.Length;
        float elapsed=Mathf.Repeat(Time.time,pageDuration);
        float blend=Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-pageDuration+transition)/transition));
        // 완전히 꺼지거나 급격히 번쩍이지 않는 느린 밝기 변화.
        currentBrightness=.58f+.42f*(.5f+.5f*Mathf.Sin(Time.time*2*Mathf.PI/pulsePeriod));
        target.GetPropertyBlock(properties);properties.SetTexture("_BaseMap",pages[currentPage]);properties.SetTexture("_NextMap",pages[(currentPage+1)%pages.Length]);
        properties.SetFloat("_PageBlend",blend);properties.SetFloat("_Brightness",currentBrightness);target.SetPropertyBlock(properties);
    }
}
