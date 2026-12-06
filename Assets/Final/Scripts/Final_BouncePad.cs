using UnityEngine;
public class Final_BouncePad:MonoBehaviour
{
    public float strength=5.5f;
    public Transform membrane;
    float lastBounce=-10;
    public int Bounces{get;private set;}
    void OnTriggerEnter(Collider other)
    {
        if(Time.time-lastBounce<.15f)return;
        var player=other.GetComponentInParent<Final_PlayerController>();
        if(player)player.Bounce(strength);
        else
        {
            var body=other.attachedRigidbody;if(!body||body.isKinematic)return;
            var velocity=body.linearVelocity;velocity.y=strength;body.linearVelocity=velocity;
        }
        lastBounce=Time.time;Bounces++;
    }
    void Update(){if(membrane){float squash=Mathf.Exp(-(Time.time-lastBounce)*7)*.3f;var s=membrane.localScale;s.y=.10f*(1-squash);membrane.localScale=s;}}
}
