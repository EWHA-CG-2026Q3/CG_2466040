using UnityEngine;

[RequireComponent(typeof(Rigidbody),typeof(CapsuleCollider))]
public class Final_SlimePhysics : MonoBehaviour
{
    public Transform body;
    public float speed=2, hopHeight=.5f, hopsPerSecond=1, acceleration=10, wanderRadius=6;
    public float phase;
    public bool stationary;
    public Vector2 worldMin=new Vector2(-48,-42),worldMax=new Vector2(48,54);
    Rigidbody rigid;
    Vector3 home,direction,bodyScale;
    float nextHop,lastGround=-10,lastBounce=-10,landSquash;
    public int obstacleBounces {get;private set;}
    public int jumps {get;private set;}
    public string lastObstacle {get;private set;}
    void Start()
    {
        rigid=GetComponent<Rigidbody>();home=transform.position;
        float a=phase*6.28f;direction=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
        if(body)bodyScale=body.localScale;
        nextHop=Time.time+.2f+Mathf.Repeat(phase,1);
        if(stationary){rigid.isKinematic=true;rigid.useGravity=false;}
    }
    void FixedUpdate()
    {
        if(stationary||rigid==null)return;
        Vector3 toHome=home-transform.position;toHome.y=0;
        if(toHome.magnitude>wanderRadius)direction=Vector3.Slerp(direction,toHome.normalized,.09f).normalized;
        Vector3 ahead=rigid.position+direction*(1+speed*.35f);
        if(ahead.x<worldMin.x)direction.x=Mathf.Abs(direction.x);
        if(ahead.x>worldMax.x)direction.x=-Mathf.Abs(direction.x);
        if(ahead.z<worldMin.y)direction.z=Mathf.Abs(direction.z);
        if(ahead.z>worldMax.y)direction.z=-Mathf.Abs(direction.z);
        if(Time.time-lastBounce>.32f)
        {
            // 긴 이동 중에도 조금씩 방향을 바꿔 같은 선을 왕복하지 않는다.
            direction=Quaternion.Euler(0,Mathf.Sin(Time.time*.37f+phase)*.3f,0)*direction;
            Vector3 planar=rigid.linearVelocity;planar.y=0;
            rigid.AddForce(Vector3.ClampMagnitude(direction*speed-planar,acceleration*Time.fixedDeltaTime),ForceMode.VelocityChange);
        }
        bool grounded=Time.time-lastGround<.1f||Physics.Raycast(transform.position+Vector3.up*.12f,Vector3.down,.28f,~(1<<2),QueryTriggerInteraction.Ignore);
        if(grounded&&Time.time>=nextHop&&hopHeight>.01f)
        {
            var velocity=rigid.linearVelocity;velocity.y=Mathf.Sqrt(2*Physics.gravity.magnitude*hopHeight);rigid.linearVelocity=velocity;
            nextHop=Time.time+1/Mathf.Max(.1f,hopsPerSecond);jumps++;
        }
        var v=rigid.linearVelocity;if(v.y>11){v.y=11;rigid.linearVelocity=v;}
        if(new Vector2(v.x,v.z).sqrMagnitude>.04f)
            rigid.MoveRotation(Quaternion.Slerp(rigid.rotation,Quaternion.LookRotation(-new Vector3(v.x,0,v.z)),Time.fixedDeltaTime*5));
        // 예상치 못한 틈으로 떨어진 경우에만 시작 바닥으로 복귀한다.
        if(rigid.position.y<-5){rigid.position=home+Vector3.up*.1f;rigid.linearVelocity=Vector3.zero;}
        Vector3 bounded=rigid.position;
        bounded.x=Mathf.Clamp(bounded.x,worldMin.x,worldMax.x);bounded.z=Mathf.Clamp(bounded.z,worldMin.y,worldMax.y);
        if((bounded-rigid.position).sqrMagnitude>.0001f)rigid.position=bounded;
    }
    void LateUpdate()
    {
        if(!body||rigid==null)return;
        landSquash=Mathf.MoveTowards(landSquash,0,Time.deltaTime*2.8f);
        float stretch=stationary?1:Mathf.Clamp(1+Mathf.Abs(rigid.linearVelocity.y)*.022f-landSquash,.7f,1.3f);
        body.localScale=Vector3.Scale(bodyScale,new Vector3(1/Mathf.Sqrt(stretch),stretch,1/Mathf.Sqrt(stretch)));
    }
    void OnCollisionEnter(Collision collision){React(collision,true);}
    void OnCollisionStay(Collision collision){React(collision,false);}
    void React(Collision collision,bool entering)
    {
        if(stationary||rigid==null)return;
        foreach(var contact in collision.contacts)
        {
            if(contact.normal.y>.6f){lastGround=Time.time;if(entering)landSquash=.25f;continue;}
            if(Mathf.Abs(contact.normal.y)>.6f||Time.time-lastBounce<.16f)continue;
            Vector3 normal=contact.normal;normal.y=0;normal.Normalize();
            if(Vector3.Dot(direction,normal)<0)direction=Vector3.Reflect(direction,normal).normalized;
            else direction=(direction+normal).normalized;
            var velocity=rigid.linearVelocity;var bounce=direction*Mathf.Max(.5f,speed);
            rigid.linearVelocity=new Vector3(bounce.x,Mathf.Max(velocity.y,.3f),bounce.z);
            lastBounce=Time.time;obstacleBounces++;lastObstacle=collision.gameObject.name;
        }
    }
}
