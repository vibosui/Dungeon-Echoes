using UnityEngine;
namespace MiniMyHeroes {
    // Purpose-built spell textures, cached and prepared behind the loading screen.
    // All textures are square, so world dimensions agree with PrototypeArt.Shape.
    public static class BossSpellArt {
        static Color R(float r,float g,float b,float a=1)=>new Color(r,g,b,a);
        static Sprite Make(string id,int n,System.Func<Vector2,Color> paint){
            var sprite=PrototypeArt.Make("v081_spell_"+id,n,n,(x,y)=>paint(new Vector2((x+.5f)/n*2-1,(y+.5f)/n*2-1)));
            sprite.texture.filterMode=FilterMode.Bilinear;return sprite;
        }
        static float Dist(Vector2 p,Vector2 a,Vector2 b)=>CombatRules.SegmentDistance(a,b,p);
        public static Sprite Seal=>Make("seal",128,p=>{
            float r=p.magnitude,a=Mathf.Atan2(p.y,p.x);
            if(r>.99f)return Color.clear;
            float ring=Mathf.Min(Mathf.Abs(r-.93f),Mathf.Abs(r-.75f));
            float rune=Mathf.Abs(Mathf.Sin(a*12));
            float spokes=Mathf.Abs(Mathf.Sin(a*6));
            float alpha=ring<.018f?.9f:r>.80f&&r<.89f&&rune<.32f?.82f:r>.34f&&r<.73f&&spokes<.065f?.45f:0;
            return R(1,.90f,.82f,alpha);
        });
        public static Sprite Lava=>Make("lava",128,p=>{
            float r=p.magnitude;if(r>.99f)return Color.clear;
            float a=Mathf.Atan2(p.y,p.x);
            float branch=Mathf.Abs(Mathf.Sin(a*5+r*9+.45f*Mathf.Sin(a*13)));
            float cracks=Mathf.Min(branch,Mathf.Abs(Mathf.Sin(r*13+Mathf.Sin(a*5))));
            float glow=Mathf.Exp(-cracks*13)*Mathf.Clamp01((1-r)*8);
            return Color.Lerp(R(.22f,.065f,.035f,.76f),R(1,.72f,.19f,.96f),glow);
        });
        public static Sprite Flame(int variant)=>Make("flame"+variant,128,p=>{
            float y=(p.y+1)*.5f;
            if(y<.025f||y>.97f)return Color.clear;
            float shift=.18f*Mathf.Sin(y*9+variant*2)+.07f*Mathf.Sin(y*23+variant);
            float width=.82f*Mathf.Pow(1-y,.72f)*(.81f+.19f*Mathf.Sin(y*17+variant));
            float d=Mathf.Abs(p.x-shift)/Mathf.Max(.015f,width);
            if(d>1)return Color.clear;
            float heat=Mathf.Clamp01((1-d)*1.25f*(1-y*.55f));
            Color outer=R(.94f,.18f,.025f),middle=R(1,.58f,.075f),core=R(1,.97f,.66f);
            Color c=heat<.5f?Color.Lerp(outer,middle,heat*2):Color.Lerp(middle,core,(heat-.5f)*2);
            c.a=Mathf.Clamp01((1-d)*6)*Mathf.Clamp01(y*18);return c;
        });
        public static Sprite FrostFloor=>Make("frost_floor",128,p=>{
            float x=p.x,y=p.y;
            float a=Mathf.Abs(Mathf.Sin(x*12+y*8+.4f*Mathf.Sin(y*14)));
            float b=Mathf.Abs(Mathf.Sin(x*8-y*16+.4f*Mathf.Sin(x*19)));
            float fracture=Mathf.Min(a,b),glow=Mathf.Exp(-fracture*17);
            Color c=Color.Lerp(R(.08f,.32f,.48f,.35f),R(.76f,.96f,1,.94f),glow);
            return c;
        });
        static bool Triangle(Vector2 p,Vector2 a,Vector2 b,Vector2 c){
            float Cross(Vector2 u,Vector2 v)=>u.x*v.y-u.y*v.x;
            float s=Cross(b-a,p-a),t=Cross(c-b,p-b),u=Cross(a-c,p-c);
            return (s>=0&&t>=0&&u>=0)||(s<=0&&t<=0&&u<=0);
        }
        public static Sprite IceCluster(int variant)=>Make("ice_cluster"+variant,128,p=>{
            Color color=Color.clear;
            // Three intersecting crystals with sharp apexes, broad roots and distinct light/dark faces.
            void Crystal(float x,float tipX,float top,float width,float baseY){
                Vector2 a=new Vector2(x-width,baseY+.14f),b=new Vector2(tipX,top),c=new Vector2(x+width,baseY+.14f),d=new Vector2(x,baseY);
                Vector2 ridge=new Vector2(x-width*.18f,baseY+.20f);
                if(Triangle(p,a,b,d)||Triangle(p,b,c,d)){
                    color=Triangle(p,a,b,ridge)||Triangle(p,a,ridge,d)?R(.26f,.62f,.84f):R(.08f,.32f,.58f);
                    if(Triangle(p,b,ridge,c))color=R(.57f,.88f,.98f);
                    if(Dist(p,b,ridge)<.019f||Dist(p,a,b)<.012f)color=R(.88f,.99f,1);
                    if(Dist(p,ridge,d)<.014f)color=R(.62f,.92f,1);
                }
            }
            float lean=(variant-1)*.10f;
            Crystal(-.47f,-.70f+lean,.37f,.31f,-.86f);
            Crystal(.43f,.72f+lean,.53f,.32f,-.84f);
            Crystal(0,lean,.96f,.40f,-.91f);
            return color;
        });
        public static Sprite Lightning(int variant)=>Make("lightning"+variant,128,p=>{
            float y=(p.y+1)*.5f;
            float x=.27f*Mathf.Sin(y*22+variant*1.8f)+.16f*Mathf.Sin(y*53+variant);
            float d=Mathf.Abs(p.x-x);
            float branch=Mathf.Min(Mathf.Abs(p.x-x-.52f*Mathf.Clamp01((y-.42f)*3)),Mathf.Abs(p.x-x+.48f*Mathf.Clamp01((.71f-y)*3)));
            if(d<.058f)return R(1,.96f,1);
            if(d<.13f)return R(.77f,.49f,1,.95f);
            float a=Mathf.Max(Mathf.Exp(-d*11)*.68f,branch<.035f?.65f:0);
            return R(.57f,.25f,1,a);
        });
        public static Sprite GroundArc=>Make("ground_arc",128,p=>{
            float x=(p.x+1)*.5f;float y=.22f*Mathf.Sin(x*49)+.16f*Mathf.Sin(x*109);
            float d=Mathf.Abs(p.y-y);
            if(d<.065f)return R(1,.94f,1);
            if(d<.18f)return R(.75f,.42f,1,.95f);
            return R(.49f,.18f,.9f,Mathf.Exp(-d*7)*.65f);
        });
        public static System.Collections.IEnumerator Prewarm(){
            var s=Seal;yield return null;s=Lava;yield return null;s=FrostFloor;yield return null;s=GroundArc;yield return null;
            for(int i=0;i<3;i++){s=Flame(i);yield return null;s=IceCluster(i);yield return null;s=Lightning(i);yield return null;}
        }
    }
}
