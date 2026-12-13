// Based on Assets/S30_Final/FinalLabel.cs, provided course label UI.
using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif

// 채점 대상 오브젝트 위에 이름표를 띄움
// Game 뷰: Play 중 L 키로 켜고 끔
// Scene 뷰: Scene 뷰 위쪽의 Gizmos 버튼으로 켜고 끔
public class Final_RequirementLabel : MonoBehaviour
{
    [SerializeField] string label = "코드 메시: 별 기둥";
    [SerializeField] Vector3 offset = new Vector3(0f, 1.5f, 0f);

    public static bool show = false;          // Game 뷰 이름표: 모든 이름표가 함께 씀
    static readonly System.Collections.Generic.List<Rect> occupied=new System.Collections.Generic.List<Rect>();
    static int lastLayoutFrame=-1;
    static EventType layoutEvent;
    public static bool reviewMode;
    public static Final_RequirementLabel[] reviewFocus;
    static int lastToggleFrame = -1;  // 한 프레임에 한 번만 바뀌도록

    void Update()
    {
        if(reviewMode)return;
        if (Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame
            && lastToggleFrame != Time.frameCount)
        {
            show = !show;
            lastToggleFrame = Time.frameCount;
        }
    }

    // Game 뷰 (Play 중)
    void OnGUI()
    {
        if (!show) return;
        if(reviewMode&&reviewFocus!=null&&System.Array.IndexOf(reviewFocus,this)<0)return;
        Camera cam = Camera.main;
        if (cam == null) return;

        if(Vector3.Distance(cam.transform.position,transform.position+offset)>40)return;
        Vector3 p = cam.WorldToScreenPoint(transform.position + offset);
        if (p.z < 0.1f || p.x < 0 || p.x > Screen.width || p.y < 0 || p.y > Screen.height) return;  // 카메라 뒤에 있으면 그리지 않음

        GUIStyle style = MakeStyle(GUI.skin.label);
        float width=Mathf.Min(380,Screen.width*.4f);
        Vector2 size=new Vector2(width,style.CalcHeight(new GUIContent(label),width)+10);
        float y = Screen.height - p.y;  // 화면 좌표와 GUI 좌표는 y 방향이 반대
        Rect rect=new Rect(Mathf.Clamp(p.x-size.x*.5f,8,Screen.width-size.x-8),Mathf.Clamp(y-size.y*.5f,8,Screen.height-size.y-8),size.x,size.y);
        if(lastLayoutFrame!=Time.frameCount||layoutEvent!=Event.current.type){occupied.Clear();lastLayoutFrame=Time.frameCount;layoutEvent=Event.current.type;}
        for(int pass=0;pass<occupied.Count+1;pass++)
        {
            bool overlap=false;
            foreach(var other in occupied)if(rect.Overlaps(other)){rect.y=other.yMax+5;overlap=true;break;}
            if(!overlap)break;
        }
        if(rect.yMax>Screen.height-8)return;
        occupied.Add(rect);
        Color previous=GUI.color;GUI.color=new Color(.015f,.025f,.05f,.82f);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=previous;
        GUI.Label(rect,label,style);
    }

#if UNITY_EDITOR
    // Scene 뷰 (Play 중이 아니어도 보임)
    void OnDrawGizmosSelected()
    {
        GUIStyle style = MakeStyle(EditorStyles.boldLabel);
        Handles.Label(transform.position + offset, label, style);
    }
#endif

    static GUIStyle MakeStyle(GUIStyle baseStyle)
    {
        GUIStyle style = new GUIStyle(baseStyle);
        style.fontSize = 18;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = new Color(.75f,1,1);
        style.wordWrap=true;
        style.padding=new RectOffset(7,7,4,4);
        style.alignment = TextAnchor.MiddleCenter;
        return style;
    }
}