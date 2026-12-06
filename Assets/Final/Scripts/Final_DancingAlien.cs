using UnityEngine;

public class Final_DancingAlien:MonoBehaviour
{
    public Transform torso,head,leftUpperArm,rightUpperArm,leftForearm,rightForearm,leftThigh,rightThigh,leftShin,rightShin;
    public bool dancing=true;
    public float phase;
    Vector3 home;
    public float MotionAmount{get;private set;}
    void Start(){home=transform.localPosition;}
    void Update()
    {
        float t=Time.time*3.6f+phase,b=dancing?1:0;
        transform.localPosition=home+Vector3.up*(.035f+Mathf.Abs(Mathf.Sin(t*2))*.08f)*b;
        torso.localRotation=Quaternion.Euler(Mathf.Sin(t*2)*5*b,Mathf.Sin(t)*16*b,Mathf.Sin(t)*10*b);
        head.localRotation=Quaternion.Euler(Mathf.Sin(t*2+1)*8*b,Mathf.Sin(t+.6f)*14*b,Mathf.Sin(t*.5f)*6*b);
        leftUpperArm.localRotation=Quaternion.Euler(Mathf.Sin(t)*28*b,0,(-35+Mathf.Sin(t+1)*38)*b);
        rightUpperArm.localRotation=Quaternion.Euler(-Mathf.Sin(t)*28*b,0,(35+Mathf.Sin(t-1)*38)*b);
        leftForearm.localRotation=Quaternion.Euler(0,Mathf.Sin(t)*25*b,(-35+Mathf.Sin(t*2)*25)*b);
        rightForearm.localRotation=Quaternion.Euler(0,-Mathf.Sin(t)*25*b,(35-Mathf.Sin(t*2)*25)*b);
        leftThigh.localRotation=Quaternion.Euler(Mathf.Sin(t)*22*b,0,-7*b);rightThigh.localRotation=Quaternion.Euler(-Mathf.Sin(t)*22*b,0,7*b);
        leftShin.localRotation=Quaternion.Euler(Mathf.Max(0,-Mathf.Sin(t))*32*b,0,0);rightShin.localRotation=Quaternion.Euler(Mathf.Max(0,Mathf.Sin(t))*32*b,0,0);
        MotionAmount=Mathf.Abs(Mathf.Sin(t))*b;
    }
}
