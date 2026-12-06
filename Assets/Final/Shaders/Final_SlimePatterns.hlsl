#ifndef FINAL_SLIME_PATTERNS
#define FINAL_SLIME_PATTERNS
float SlimeHash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float SlimePattern(float3 local,float type,float scale,float seed)
{
    // Cylindrical coordinates keep the markings attached during the surface deformation.
    float2 p=float2(atan2(local.z,local.x)*.15915494+.5,local.y)*scale+float2(seed,0);
    float2 cell=floor(p),q=frac(p)-.5;float d=1;
    if(type<.5)return 0;
    if(type<1.5)d=length(q)-.19;
    else if(type<2.5)
    {
        q+=(float2(SlimeHash(cell),SlimeHash(cell+31))-.5)*.14;
        float a=atan2(q.y,q.x),r=length(q)*(1+.2*sin(a*3+SlimeHash(cell)*6.28));
        d=abs(r-.245)-.07;
        if(SlimeHash(cell+7)>.75)d=min(d,length(q-float2(.24,-.23))-.065);
    }
    else if(type<3.5)d=abs(sin(p.x*3.14159+p.y*1.8))-.38;
    else if(type<4.5)
    {
        q.y=-q.y+.035;q*=1.65;
        float a=atan2(q.x,q.y)/3.14159;float r=length(q);
        float h=(13*a*a-22*abs(a)+10)/(6-5*abs(a));d=r-h*.42;
    }
    else if(type<5.5)
    {
        float a=atan2(q.y,q.x)+1.5707963;
        d=length(q)-lerp(.13,.32,pow(.5+.5*cos(a*5),2));
    }
    else
    {
        // Repeating elliptical alien seal, eyes and split rune stroke.
        float head=length(q/float2(.28,.37))-1;
        float eyes=min(length((q-float2(-.1,.045))/float2(.065,.095)),length((q-float2(.1,.045))/float2(.065,.095)))-1;
        float rim=abs(head)*.22-.028;
        float rune=max(abs(q.x)-.026,abs(q.y+.04)-.19);
        d=min(rim,min(eyes*.06,rune));
    }
    float aa=max(fwidth(d),.008);return 1-smoothstep(-aa,aa,d);
}
float3 SlimeMarkings(float3 color,float3 local,float type,float scale,float seed,float4 ink)
{
    float mark=SlimePattern(local,type,scale,seed);
    return lerp(color,ink.rgb,mark*ink.a);
}
#endif
