using UnityEngine;

// 선·호·고리도 사각형/삼각형으로 분해한 뒤 무게중심 좌표로 픽셀을 칠한다.
public static class Final_AlienAlphabet
{
    public static Texture2D Rasterize(int seed,bool menu)
    {
        int width=menu?1536:192,height=menu?256:192;
        var pixels=new Color[width*height];
        for(int i=0;i<pixels.Length;i++)pixels[i]=menu?new Color(.006f,.012f,.013f,1):Color.clear;
        var random=new System.Random(seed);
        Color ink=Color.Lerp(new Color(.45f,1,.73f),new Color(.75f,.65f,1),Mathf.Repeat(seed*.17f,1));
        void Triangle(Vector2 a,Vector2 b,Vector2 c,Color color)
        {
            float denominator=(b.y-c.y)*(a.x-c.x)+(c.x-b.x)*(a.y-c.y);if(Mathf.Abs(denominator)<.0001f)return;
            int x0=Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(a.x,Mathf.Min(b.x,c.x))),0,width-1),x1=Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(a.x,Mathf.Max(b.x,c.x))),0,width-1);
            int y0=Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(a.y,Mathf.Min(b.y,c.y))),0,height-1),y1=Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(a.y,Mathf.Max(b.y,c.y))),0,height-1);
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++)
            {
                float u=((b.y-c.y)*(x+.5f-c.x)+(c.x-b.x)*(y+.5f-c.y))/denominator;
                float v=((c.y-a.y)*(x+.5f-c.x)+(a.x-c.x)*(y+.5f-c.y))/denominator;
                if(u>=0&&v>=0&&u+v<=1){float grad=.86f+.14f*Mathf.Clamp01((y+.5f)/height);pixels[y*width+x]=new Color(color.r*grad,color.g*grad,color.b*grad,1);}
            }
        }
        void Line(Vector2 a,Vector2 b,float thickness,Color color)
        {Vector2 d=b-a;if(d.sqrMagnitude<.01f)return;Vector2 p=new Vector2(-d.y,d.x).normalized*thickness*.5f;Triangle(a-p,a+p,b+p,color);Triangle(a-p,b+p,b-p,color);}
        void Arc(Vector2 center,float radius,float start,float sweep,float thickness,Color color)
        {int steps=Mathf.Max(8,Mathf.CeilToInt(Mathf.Abs(sweep)/12));Vector2 last=center+new Vector2(Mathf.Cos(start*Mathf.Deg2Rad),Mathf.Sin(start*Mathf.Deg2Rad))*radius;
         for(int i=1;i<=steps;i++){float a=(start+sweep*i/steps)*Mathf.Deg2Rad;Vector2 next=center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius;Line(last,next,thickness,color);last=next;}}
        void Dot(Vector2 p,float r,Color color){Arc(p,r*.55f,0,360,r,color);}
        void Glyph(Vector2 origin,Vector2 size,int id)
        {
            Vector2 P(float x,float y)=>origin+Vector2.Scale(new Vector2(x,y),size);
            float stroke=Mathf.Max(1.5f,size.x*.052f);int style=id%7;
            // 가느다란 중심획과 어긋난 짧은 가지: 고대 비문 같은 비대칭 문자.
            Line(P(.46f,.12f),P(.54f,.88f),stroke,ink);
            int branches=2+id%4;
            for(int j=0;j<branches;j++)
            {
                float y=.24f+j*.5f/Mathf.Max(1,branches-1),side=(j+id)%2==0?-1:1;
                Line(P(.5f,y),P(.5f+side*(.22f+(id+j)%2*.1f),y+.12f),stroke,ink);
                if((id+j)%3==0)Line(P(.5f+side*.22f,y+.12f),P(.5f+side*.22f,y+.25f),stroke*.75f,ink);
            }
            if(style==0||style==3)Arc(P(.52f,.55f),size.x*.34f,40+id%40,255,stroke*.85f,ink);
            if(style==1||style==5){Line(P(.14f,.7f),P(.82f,.7f),stroke,ink);Line(P(.14f,.7f),P(.14f,.46f),stroke,ink);}
            if(style==2||style==6){Line(P(.25f,.75f),P(.74f,.87f),stroke,ink);Line(P(.74f,.87f),P(.8f,.55f),stroke,ink);Arc(P(.4f,.35f),size.x*.23f,100,230,stroke,ink);}
            if(style==4){Arc(P(.5f,.78f),size.x*.22f,0,315,stroke,ink);Line(P(.22f,.2f),P(.78f,.2f),stroke,ink);}
            for(int k=0;k<1+id%3;k++)Dot(P(.86f,.25f+k*.19f),stroke*.85f,Color.Lerp(ink,Color.white,.3f));
            // 작은 쐐기는 획의 끝에만 사용한다.
            if(id%2==0)Triangle(P(.38f,.1f),P(.62f,.1f),P(.49f,.02f),ink);
        }
        if(menu)
        {
            for(int panel=0;panel<4;panel++)
            {
                float left=panel*384;
                // 패널마다 고리 모양 인장과 서로 다른 문자열을 새긴다.
                Vector2 seal=new Vector2(left+60,143);
                Arc(seal,38,seed%70,300,2.3f,ink);Arc(seal,29,110,250,1.5f,ink);
                Glyph(seal-new Vector2(19,31),new Vector2(38,62),seed+panel*17);
                for(int j=0;j<9;j++){float a=j*Mathf.PI*2/9;Line(seal+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*42,seal+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*47,1.5f,ink);}
                for(int row=0;row<3;row++)for(int col=0;col<6;col++)
                {int id=random.Next(1,10000);Glyph(new Vector2(left+116+col*39,42+row*59),new Vector2(29,48),id);}
                Line(new Vector2(left+23,224),new Vector2(left+359,224),1.1f,ink*.55f);
                for(int k=0;k<11;k++)Line(new Vector2(left+26+k*31,26),new Vector2(left+26+k*31,31+(k%3)*3),1.3f,ink*.65f);
            }
        }
        else Glyph(new Vector2(24,12),new Vector2(140,162),seed);
        var texture=new Texture2D(width,height,TextureFormat.RGBA32,false){name="Rasterized cryptic runes"};texture.SetPixels(pixels);texture.Apply();texture.wrapMode=TextureWrapMode.Clamp;texture.filterMode=FilterMode.Bilinear;return texture;
    }
}
