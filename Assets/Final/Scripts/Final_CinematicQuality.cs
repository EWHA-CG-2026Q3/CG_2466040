using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Final_CinematicQuality:MonoBehaviour
{
    public UniversalRenderPipelineAsset highQualityPipeline;
    RenderPipelineAsset oldPipeline;
    int oldVsync,oldTarget;
    void OnEnable()
    {
        oldPipeline=QualitySettings.renderPipeline;oldVsync=QualitySettings.vSyncCount;oldTarget=Application.targetFrameRate;
        if(highQualityPipeline)QualitySettings.renderPipeline=highQualityPipeline;
        QualitySettings.vSyncCount=1;Application.targetFrameRate=60;
        if(!Application.isEditor)Screen.SetResolution(2560,1440,FullScreenMode.FullScreenWindow);
    }
    void OnDisable(){QualitySettings.renderPipeline=oldPipeline;QualitySettings.vSyncCount=oldVsync;Application.targetFrameRate=oldTarget;}
}
