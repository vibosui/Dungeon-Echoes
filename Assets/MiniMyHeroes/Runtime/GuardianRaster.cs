using UnityEngine;
namespace MiniMyHeroes {
    // Draw each primitive once over its bounding rectangle, avoiding allocations per pixel.
    internal sealed class GuardianRaster {
        public readonly Color[] Pixels;
        readonly int n;
        const float Min=-5,Span=52;
        static readonly Color Edge=new Color(.075f,.055f,.09f);
        public GuardianRaster(int size){n=size;Pixels=new Color[n*n];}
        int Index(float x)=>Mathf.Clamp(Mathf.FloorToInt((x-Min)/Span*n),0,n-1);
        float Coord(int x)=>Min+(x+.5f)*Span/n;
        void Set(int x,int y,Color c){Pixels[(n-1-y)*n+x]=c;}
        static float Dist(Vector2 p,Vector2 a,Vector2 b){
            Vector2 d=b-a;float t=Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude));
            return (p-a-d*t).magnitude;
        }
        public void Polygon(Vector2[] points,Vector2 offset,Color tint,Color dark,Color silver){
            float x0=100,y0=100,x1=-100,y1=-100;
            for(int i=0;i<points.Length;i++){points[i]+=offset;x0=Mathf.Min(x0,points[i].x);x1=Mathf.Max(x1,points[i].x);y0=Mathf.Min(y0,points[i].y);y1=Mathf.Max(y1,points[i].y);}
            for(int y=Index(y0);y<=Index(y1);y++)for(int x=Index(x0);x<=Index(x1);x++){
                Vector2 p=new Vector2(Coord(x),Coord(y));bool inside=false;
                for(int i=0,j=points.Length-1;i<points.Length;j=i++){
                    Vector2 a=points[i],b=points[j];
                    if((a.y>p.y)!=(b.y>p.y)&&p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
                }
                if(!inside)continue;
                float d=100;
                for(int i=0,j=points.Length-1;i<points.Length;j=i++)d=Mathf.Min(d,Dist(p,points[i],points[j]));
                float shade=Mathf.Clamp01(.76f+.18f*Mathf.Sin(p.x*.32f-p.y*.23f)+.05f*Mathf.Sin(p.y*1.4f));
                Color c=d<.20f?Edge:Color.Lerp(dark,tint,shade);
                if(d>.20f&&d<.55f)c=Color.Lerp(c,silver,.34f);
                Set(x,y,c);
            }
        }
        public void Line(Vector2 a,Vector2 b,float width,Color c){
            for(int y=Index(Mathf.Min(a.y,b.y)-width);y<=Index(Mathf.Max(a.y,b.y)+width);y++)
                for(int x=Index(Mathf.Min(a.x,b.x)-width);x<=Index(Mathf.Max(a.x,b.x)+width);x++)
                    if(Dist(new Vector2(Coord(x),Coord(y)),a,b)<width)Set(x,y,c);
        }
    }
}
