using UnityEngine;
using UnityEngine.InputSystem;
public class Final_PlayerInteraction:MonoBehaviour
{
    public Camera view;
    Final_AlienInteractable nearest;
    Final_OpeningSequence opening;
    Final_PlayerController player;
    public int Interactions{get;private set;}
    void Start(){player=GetComponent<Final_PlayerController>();if(!view)view=Camera.main;opening=FindFirstObjectByType<Final_OpeningSequence>();}
    void Update()
    {
        nearest=null;if((opening&&!opening.HasControl)||(player&&(!player.LookCaptured||player.SettingsOpen)))return;
        float best=float.MaxValue;
        foreach(var prop in FindObjectsByType<Final_AlienInteractable>(FindObjectsSortMode.None))
        {
            float d=Vector3.Distance(transform.position,prop.transform.position);
            if(d<prop.range&&d<best){best=d;nearest=prop;}
        }
        var keys=Keyboard.current;if(keys==null)return;
        if(nearest&&keys.eKey.wasPressedThisFrame){nearest.Interact();Interactions++;}
        if(keys.fKey.wasPressedThisFrame)
        {
            var center=view.transform.position+view.transform.forward*1.6f;
            foreach(var actor in FindObjectsByType<Final_SlimePhysics>(FindObjectsSortMode.None))if(Vector3.Distance(actor.transform.position+Vector3.up*.5f,center)<1.8f)actor.Celebrate(transform.position);
        }
    }
    void OnGUI()
    {
        if(opening&&!opening.HasControl)return;
        var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.Max(14,Screen.height/55),alignment=TextAnchor.MiddleCenter};
        if(player&&!player.LookCaptured&&!player.SettingsOpen){GUI.Label(new Rect(0,Screen.height*.45f,Screen.width,50),"화면 클릭 · 마우스로 둘러보기",style);}
        if(nearest){GUI.color=new Color(.75f,1,.88f);GUI.Label(new Rect(0,Screen.height*.83f,Screen.width,45),"[E]  "+nearest.label,style);}
        GUI.color=new Color(1,1,1,.65f);GUI.Label(new Rect(0,Screen.height-42,Screen.width,30),"WASD  이동    마우스  시선    휠  이동 속도    W / Space  점프    E / F  상호작용    C  CCTV    F1  설정    Esc  마우스 해제",style);GUI.color=Color.white;
    }
}
