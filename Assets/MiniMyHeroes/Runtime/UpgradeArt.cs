using UnityEngine;
namespace MiniMyHeroes {
    public static class UpgradeArt {
        static Color Tone(Element e)=>e==Element.None?new Color(.67f,.89f,1):ElementalVfx.Tint(e);
        public static Sprite Emblem(AttackUpgrade upgrade)=>PrototypeArt.Make("v10_upgrade_"+upgrade,192,192,(x,y)=>{
            Vector2 p=new Vector2((x-95.5f)/95.5f,(y-95.5f)/95.5f);
            float r=p.magnitude,a=Mathf.Atan2(p.y,p.x);
            Color gold=new Color(.92f,.69f,.32f),blue=new Color(.40f,.80f,1),t=upgrade==AttackUpgrade.Wide?gold:blue;
            Color c=new Color(.03f,.05f,.085f,Mathf.Clamp01((1-r)*5));
            if(r>.98f)return Color.clear;
            if(Mathf.Abs(r-.90f)<.012f||Mathf.Abs(r-.82f)<.008f)c=t;
            if(r>.84f&&r<.88f&&Mathf.Abs(Mathf.Sin(a*12))<.16f)c=t;
            Vector2 d=new Vector2(.65f,.68f).normalized,n=new Vector2(-d.y,d.x);
            float along=Vector2.Dot(p,d),across=Vector2.Dot(p,n);
            if(upgrade==AttackUpgrade.Wide){
                float arc=Mathf.Abs(r-.57f);
                if(a>-.95f&&a<2.3f&&arc<.10f)c=Color.Lerp(t,Color.white,Mathf.Clamp01(1-arc*10));
                if(a>-.95f&&a<2.3f&&Mathf.Abs(r-.39f)<.018f)c=t;
            }else{
                float v=p.y;
                float edge=.63f-.85f*v*v;
                float dist=Mathf.Abs(p.x-edge);
                if(Mathf.Abs(v)<.84f&&dist<.16f)c=Color.Lerp(t,Color.white,Mathf.Clamp01(1-dist*8));
                if(Mathf.Abs(v)<.65f&&Mathf.Abs(p.x-edge+.23f)<.028f)c=t;
            }
            if(along>-.22f&&along<.66f&&Mathf.Abs(across)<Mathf.Min(.075f,(.66f-along)*.55f))c=across>0?Color.white:new Color(.48f,.62f,.75f);
            if(along>-.32f&&along<-.22f&&Mathf.Abs(across)<.19f)c=gold;
            if(along>-.64f&&along<-.32f&&Mathf.Abs(across)<.045f)c=new Color(.60f,.36f,.22f);
            return c;
        });
        public static Sprite Wave(Element element,int stage){
            var sprite=PrototypeArt.Make("v10_energy_"+element+"_"+stage,128,128,(x,y)=>{
                float u=(x-63.5f)/63.5f,v=(y-63.5f)/63.5f,av=Mathf.Abs(v);
                if(av>.98f)return Color.clear;
                float env=1-v*v;
                float edge=.34f-.68f*v*v;
                float jag=element==Element.Lightning?.045f*Mathf.Sin(v*40):element==Element.Ice?.035f*Mathf.Sin(v*28):element==Element.Fire?.04f*Mathf.Sin(v*33):0;
                edge+=jag*env;
                float d=edge-u,w=(stage==1?.35f:.24f)*env;
                Color t=Tone(element);
                float outer=Mathf.Abs(d);
                if(d<-.02f&&outer<.10f*env)return new Color(t.r,t.g,t.b,.22f*(1-outer/(.10f*env)));
                if(d>=0&&d<w){
                    float k=d/Mathf.Max(.001f,w);
                    Color c=Color.Lerp(Color.white,t,Mathf.Clamp01(k*2));c.a=Mathf.Clamp01((1-k)*3)*Mathf.Clamp01(env*7);
                    return c;
                }
                float trailing=Mathf.Abs(d-w-.16f*env);
                if(trailing<.025f&&av<.76f)return new Color(t.r,t.g,t.b,.58f*(1-av));
                if(element==Element.Lightning&&Mathf.Abs(d-.10f*Mathf.Sin(v*25))<.018f)return Color.white;
                return Color.clear;
            });sprite.texture.filterMode=FilterMode.Bilinear;return sprite;
        }
        public static System.Collections.IEnumerator Prewarm(){
            var a=Emblem(AttackUpgrade.Wide);yield return null;a=Emblem(AttackUpgrade.Energy);yield return null;
            for(int e=0;e<=3;e++)for(int stage=0;stage<3;stage++){a=Wave((Element)e,stage);yield return null;}
        }
    }
}
