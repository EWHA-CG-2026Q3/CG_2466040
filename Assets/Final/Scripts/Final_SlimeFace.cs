using UnityEngine;

// Facial details follow the deforming gel instead of floating in front of it.
[ExecuteAlways, DefaultExecutionOrder(20), RequireComponent(typeof(Final_SlimeSurface))]
public class Final_SlimeFace : MonoBehaviour
{
    public Transform[] eyes, highlights, glints;
    public Transform mouth;
    public Transform spectacles;
    public bool sleepy;
    public float phase;
    Final_SlimeSurface surface;
    void OnEnable(){surface=GetComponent<Final_SlimeSurface>();LateUpdate();}
    void LateUpdate()
    {
        if(!surface)return;
        float time=Application.isPlaying?Time.time:0;
        float cycle=Mathf.Repeat(time+phase*7,4.2f+Mathf.Repeat(phase,2));
        float blink=Application.isPlaying?1-Mathf.SmoothStep(0,1,Mathf.Sin(Mathf.Clamp01(cycle/.18f)*Mathf.PI)):1;
        for(int i=0;i<2;i++)
        {
            if(eyes==null||eyes.Length<=i||!eyes[i])continue;
            float x=i==0?-.2f:.2f;
            var anchor=surface.FrontSurface(x,.64f);anchor.z-=.018f;
            eyes[i].localPosition=anchor;
            if(!sleepy)eyes[i].localScale=new Vector3(.135f,.216f*Mathf.Lerp(.08f,1,blink),.081f);
            if(highlights!=null&&highlights.Length>i&&highlights[i])
            {
                highlights[i].localPosition=anchor+new Vector3(-.025f,.044f*blink,-.042f);
                highlights[i].localScale=Vector3.one*(.035f*blink);
            }
            if(glints!=null&&glints.Length>i&&glints[i])
            {
                glints[i].localPosition=anchor+new Vector3(.024f,-.036f*blink,-.04f);
                glints[i].localScale=Vector3.one*(.014f*blink);
            }
        }
        if(mouth){var p=surface.FrontSurface(0,.405f);p.z-=.018f;mouth.localPosition=p;}
        if(spectacles){var p=spectacles.localPosition;p.z=surface.FrontSurface(0,.64f).z-.11f+.59f;spectacles.localPosition=p;}
    }
}
