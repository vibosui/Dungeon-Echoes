using UnityEngine;
namespace MiniMyHeroes {
    public static class HudArt {
        public static Sprite Frame=>PrototypeArt.Make("v07_skill_frame",96,96,(x,y)=>{
            float u=(x-47.5f)/47.5f,v=(y-47.5f)/47.5f;
            float d=Mathf.Max(Mathf.Abs(u),Mathf.Abs(v))+.28f*Mathf.Min(Mathf.Abs(u),Mathf.Abs(v));
            if(d>1.03f)return Color.clear;
            if(d>.93f)return new Color(.54f+.20f*v,.40f+.14f*v,.22f,1);
            if(d>.86f)return new Color(.18f,.15f,.12f);
            return new Color(.04f,.055f,.08f,.92f);
        });
        static float Dist(Vector2 p,Vector2 a,Vector2 b){Vector2 d=b-a;return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.001f,d.sqrMagnitude)));}
        public static Sprite Icon(int k)=>PrototypeArt.Make("v07_skill_"+k,64,64,(x,y)=>{
            Vector2 p=new Vector2((x-31.5f)/31.5f,(y-31.5f)/31.5f);
            if(k==1){
                float a=Mathf.Abs(p.x),v=p.y;
                float width=.66f*(1-Mathf.Clamp01((v+.15f)/1.2f))+.11f*Mathf.Sin(v*13);
                if(v<-.72f||v>.91f||a>width)return Color.clear;
                return new Color(1,.65f+.30f*(1-a),.42f,1);
            }
            if(k==3)return Mathf.Abs(p.x)<.11f&&p.y<.42f&&p.y>-.8f||p.y>.08f&&Mathf.Abs(Mathf.Abs(p.x)-(.75f-p.y))<.11f?Color.white:Color.clear;
            Vector2 a1=new Vector2(-.65f,-.65f),b1=new Vector2(.70f,.72f);
            if(Dist(p,a1,b1)<.11f&&p.x+p.y>-.65f)return Color.white;
            if(Dist(p,new Vector2(-.63f,-.22f),new Vector2(-.22f,-.63f))<.085f)return Color.white;
            if(k==2&&Dist(p,new Vector2(.62f,-.65f),new Vector2(-.70f,.72f))<.10f)return Color.white;
            return Color.clear;
        });
    }
}
