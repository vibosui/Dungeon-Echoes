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
        // Layered mineral formations: hexagonal prisms, chipped crowns, reflective edges and smaller offshoots.
        public static Sprite IceCluster(int variant)=>Make("v10_ice_cluster"+variant,192,p=>{
            Color c=Color.clear;
            void Face(Vector2 a,Vector2 b,Vector2 d,Color col){
                if(Triangle(p,a,b,d)){
                    float light=.84f+.16f*Mathf.Clamp01((p.y+1)*.5f);
                    c=new Color(col.r*light,col.g*light,col.b*light,1);
                }
            }
            void Quad(Vector2 a,Vector2 b,Vector2 d,Vector2 e,Color col){Face(a,b,d,col);Face(a,d,e,col);}
            void Crystal(float x,float lean,float bottom,float top,float width){
                float h=top-bottom;
                Vector2 A=new Vector2(x-width,bottom+.07f),B=new Vector2(x-width*.17f,bottom),C=new Vector2(x+width,bottom+.08f);
                Vector2 D=new Vector2(x+lean-width*.72f,top-h*.29f),E=new Vector2(x+lean-width*.09f,top-h*.23f),F=new Vector2(x+lean+width*.69f,top-h*.34f);
                Vector2 G=new Vector2(x+lean,top);
                Quad(A,D,E,B,R(.24f,.60f,.79f));Quad(B,E,F,C,R(.09f,.29f,.53f));
                Face(D,G,E,R(.69f,.93f,1));Face(E,G,F,R(.34f,.72f,.91f));
                if(Dist(p,A,D)<.009f||Dist(p,D,G)<.012f||Dist(p,G,E)<.012f||Dist(p,E,B)<.010f)c=R(.82f,.97f,1);
                if(Dist(p,C,F)<.010f||Dist(p,F,G)<.009f)c=R(.38f,.77f,.94f);
                Vector2 q=Vector2.Lerp(A,D,.48f),r=Vector2.Lerp(B,E,.60f),s=Vector2.Lerp(B,E,.34f);
                if(Triangle(p,q,r,s))c=Color.Lerp(c,R(.67f,.92f,1),.32f);
            }
            float v=(variant-1)*.06f;
            Crystal(-.55f,-.20f+v,-.75f,.45f,.23f);
            Crystal(.54f,.19f-v,-.76f,.60f,.25f);
            Crystal(-.25f,-.13f,-.85f,.72f,.28f);
            Crystal(.18f,.13f+v,-.86f,.96f,.31f);
            Crystal(-.60f,-.20f,-.91f,-.12f,.15f);
            Crystal(.62f,.13f,-.91f,-.02f,.16f);
            Crystal(-.07f,-.11f,-.94f,.25f,.21f);
            return c;
        });
        public static Sprite FrostMist=>Make("v10_frost_mist",128,p=>{
            float r=p.magnitude;
            float n=.72f+.18f*Mathf.Sin(p.x*13+p.y*9)+.10f*Mathf.Sin(p.y*23-p.x*6);
            return R(.70f,.90f,1,Mathf.Pow(Mathf.Clamp01(1-r),1.8f)*n*.8f);
        });
        public static Sprite SnowRune=>Make("v10_snow_rune",128,p=>{
            float r=p.magnitude;if(r>.98f)return Color.clear;
            float a=Mathf.Atan2(p.y,p.x),arm=Mathf.Abs(Mathf.Sin(a*3))*r;
            float branch=Mathf.Abs(Mathf.Sin((a+.27f)*6))*r;
            float glow=Mathf.Max(Mathf.Exp(-arm*90)*(r<.80f?1:0),Mathf.Exp(-branch*100)*(r>.40f&&r<.70f?.75f:0));
            glow=Mathf.Max(glow,Mathf.Exp(-Mathf.Abs(r-.91f)*95)*.65f);
            return R(.74f,.96f,1,glow);
        });
        static float BoltX(float y,int variant){
            float q=Mathf.Clamp01(y)*12;
            int n=Mathf.FloorToInt(q);
            float A(int k)=>.29f*Mathf.Sin(k*2.71f+variant*1.73f)+.13f*Mathf.Sin(k*5.13f+variant);
            return Mathf.Lerp(A(n),A(n+1),q-n);
        }
        public static Sprite Lightning(int variant)=>Make("v10_lightning"+variant,192,p=>{
            float y=(p.y+1)*.5f,x=BoltX(y,variant);
            float d=Mathf.Abs(p.x-x);
            float fork=100;
            for(int k=0;k<4;k++){
                float start=.13f+k*.22f,dy=y-start;
                if(dy<0||dy>.30f)continue;
                float s=k%2==0?-1:1;
                float branch=BoltX(start,variant)+s*dy*2.3f+.08f*Mathf.Sin(dy*48);
                fork=Mathf.Min(fork,Mathf.Abs(p.x-branch));
            }
            float core=.026f+.018f*Mathf.Sin(y*31+variant);
            if(d<core||fork<.012f)return R(1,.98f,1);
            if(d<.090f||fork<.034f)return R(.82f,.61f,1,.96f);
            float a=Mathf.Max(Mathf.Exp(-d*11)*.78f,Mathf.Exp(-fork*24)*.55f);
            return R(.54f,.23f,1,a);
        });
        public static Sprite GroundArc=>Make("v10_ground_arc",192,p=>{
            float x=(p.x+1)*.5f;
            float y=BoltX(x,1)*1.1f+.13f*Mathf.Sin(x*83);
            float d=Mathf.Abs(p.y-y),f=Mathf.Abs(p.y-y-.28f*Mathf.Sin(x*19));
            if(d<.05f||f<.016f)return R(1,.96f,1);
            if(d<.16f||f<.06f)return R(.75f,.42f,1,.94f);
            return R(.49f,.18f,.9f,Mathf.Max(Mathf.Exp(-d*7)*.65f,Mathf.Exp(-f*15)*.45f));
        });
        public static Sprite ThunderRing=>Make("v10_thunder_ring",128,p=>{
            float a=Mathf.Atan2(p.y,p.x),r=p.magnitude;
            float edge=.80f+.065f*Mathf.Sin(a*13)+.045f*Mathf.Sin(a*29);
            float d=Mathf.Abs(r-edge);
            if(d<.013f)return R(1,.95f,1);
            if(d<.045f)return R(.79f,.49f,1,.92f);
            return R(.53f,.24f,1,Mathf.Exp(-d*29)*.54f);
        });
        public static System.Collections.IEnumerator Prewarm(){
            var s=Seal;yield return null;s=Lava;yield return null;s=FrostFloor;yield return null;s=GroundArc;yield return null;
            for(int i=0;i<3;i++){s=Flame(i);yield return null;s=IceCluster(i);yield return null;s=Lightning(i);yield return null;}
            s=FrostMist;yield return null;s=SnowRune;yield return null;s=ThunderRing;yield return null;
        }
    }
}
