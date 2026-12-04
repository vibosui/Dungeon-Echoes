using UnityEngine;
namespace MiniMyHeroes {
    public static class EnemyArt {
        static Color Hex(string value){ColorUtility.TryParseHtmlString("#"+value,out var c);return c;}
        static float Segment(Vector2 p,Vector2 a,Vector2 b) {Vector2 d=b-a;return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude)));}
        public static Sprite Frame(EnemyKind kind,bool moving,int frame) => Make(kind,moving,Mathf.Abs(frame)%(moving?4:2),-1,false);
        public static Sprite Attack(EnemyKind kind,int phase)=>Make(kind,false,0,Mathf.Clamp(phase,0,1),false);
        public static Sprite Hero(bool moving,int frame,int attack=-1)=>Make(EnemyKind.Melee,moving,Mathf.Abs(frame)%(moving?4:2),attack,true);
        static Sprite Make(EnemyKind kind,bool moving,int f,int attack,bool hero) {
            int n=kind==EnemyKind.Boss?88:56;
            return PrototypeArt.Make("v061_actor_"+kind+"_"+moving+"_"+f+"_"+attack+"_"+hero,n,n,(x,y)=>Pixel(kind,new Vector2((x+.5f)/n*40,(n-y-.5f)/n*40),moving,f,attack,hero));
        }
        static Color Pixel(EnemyKind kind,Vector2 p,bool moving,int f,int attack,bool hero) {
            bool boss=kind==EnemyKind.Boss, archer=kind==EnemyKind.Shooter;
            Color edge=Hex("171A25"),dark=Hex(hero?"233B59":boss?"40202E":archer?"2B4135":"343D34");
            Color main=Hex(hero?"446B96":boss?"803548":archer?"54754D":"657D64");
            Color steel=Hex(hero?"B1C4D2":boss?"A96764":archer?"9CA87D":"A5B0A0");
            Color gold=Hex(boss?"DB9B58":"C8A465"),light=Hex(boss?"F3BA9B":"E1E4D9"),eye=Hex(boss?"FFCE67":archer?"D7E9A1":"EAF5FF");
            Color c=Color.clear;
            float bob=moving?(f%2)*.75f:f*.45f, stride=moving?(f==0?-2.4f:f==2?2.4f:0):0;
            if(attack==0)bob=1.2f;
            Vector2 q=p-Vector2.up*bob;
            void Oval(Vector2 at,Vector2 center,Vector2 rad,Color color) {
                Vector2 u=new Vector2((at.x-center.x)/rad.x,(at.y-center.y)/rad.y);
                if(u.sqrMagnitude>1)return;
                float shade=Mathf.Clamp01(.69f-.22f*u.x-.20f*u.y+.12f*(1-u.sqrMagnitude));
                c=Color.Lerp(dark,color,shade);
                if(u.sqrMagnitude>.87f)c=edge;
                else if(u.y<-.48f&&u.x<.2f)c=Color.Lerp(c,light,.23f);
            }
            void Limb(Vector2 at,Vector2 a,Vector2 b,float width,Color color) {
                float dist=Segment(at,a,b);
                if(dist>width)return;
                c=dist>width-.55f?edge:Color.Lerp(dark,color,Mathf.Clamp01(.65f+.22f*(b.x-at.x)/Mathf.Max(1,width)));
            }
            void Line(Vector2 at,Vector2 a,Vector2 b,float w,Color col) {if(Segment(at,a,b)<=w)c=col;}
            Limb(p,new Vector2(16,26),new Vector2(14-stride,34),boss?3.6f:2.9f,steel);
            Oval(p,new Vector2(15-stride,35.6f),new Vector2(boss?5:3.6f,1.7f),steel);
            Limb(p,new Vector2(23,26),new Vector2(24+stride,34),boss?3.7f:2.9f,steel);
            Oval(p,new Vector2(25+stride,35.6f),new Vector2(boss?5:3.8f,1.7f),steel);
            Limb(q,new Vector2(13,14),new Vector2(8+stride*.5f,30),boss?5f:3.0f,dark);
            Oval(q,new Vector2(19,21),new Vector2(boss?9.2f:7.1f,9.0f),main);
            Oval(q,new Vector2(19,17.5f),new Vector2(boss?8.4f:6.1f,4.5f),steel);
            Line(q,new Vector2(14,21),new Vector2(23,24),.43f,gold);
            Line(q,new Vector2(14,24.5f),new Vector2(25,24.5f),.58f,gold);
            Oval(q,new Vector2(20,24.5f),new Vector2(1.8f,1.4f),gold);
            for(int k=0;k<3;k++)Line(q,new Vector2(15,26+k*1.25f),new Vector2(23,26+k*1.25f),.28f,dark);
            Oval(q,new Vector2(19,9.6f),new Vector2(boss?7.6f:6.6f,7.5f),archer?main:steel);
            if(archer) {
                Oval(q,new Vector2(22,11),new Vector2(4.4f,4.2f),Hex("B79878"));
                Line(q,new Vector2(21,10.2f),new Vector2(25,10.2f),.7f,edge);
                Line(q,new Vector2(24,10.1f),new Vector2(25,10.1f),.35f,eye);
                Line(q,new Vector2(15,4),new Vector2(24,8),.7f,steel);
            } else {
                Line(q,new Vector2(17,10),new Vector2(25,10),1.25f,edge);
                Line(q,new Vector2(21,10),new Vector2(25,10),.48f,eye);
                Line(q,new Vector2(21,12),new Vector2(25,14),.6f,dark);
                Line(q,new Vector2(15,5),new Vector2(20,3.5f),.7f,light);
            }
            if(boss) {
                Limb(q,new Vector2(13,7),new Vector2(9,1.5f),1.65f,gold);
                Limb(q,new Vector2(24,6),new Vector2(29,1.5f),1.65f,gold);
                for(int k=0;k<3;k++)Line(q,new Vector2(12+k*2,14),new Vector2(9+k*2,10),.5f,gold);
                Oval(q,new Vector2(12,16),new Vector2(4.2f,3.6f),steel);
            }
            Vector2 shoulder=new Vector2(25,16),hand=attack==0?new Vector2(24,12):attack==1?new Vector2(31,19):new Vector2(27,22);
            if(archer)hand=attack>=0?new Vector2(29,16):new Vector2(27,20);
            Limb(q,shoulder,hand,boss?3.1f:2.1f,steel);
            Oval(q,shoulder,new Vector2(boss?4.6f:3.0f,3.1f),steel);
            Oval(q,hand,new Vector2(1.8f,1.8f),gold);
            if(archer) {
                Vector2 bow=hand+new Vector2(3,0);
                float dy=q.y-bow.y;
                if(Mathf.Abs(dy)<8) {
                    float bx=bow.x+2.8f*(1-dy*dy/64);
                    if(Mathf.Abs(q.x-bx)<.76f)c=gold;
                    float stringX=bow.x-(attack==0?6.0f:0)*(1-Mathf.Abs(dy)/8);
                    if(Mathf.Abs(q.x-stringX)<.33f)c=light;
                }
                if(attack==0)Line(q,hand-new Vector2(6,0),hand+new Vector2(8,0),.35f,light);
                Line(q,new Vector2(9,20),new Vector2(11,12),1.0f,Hex("775840"));
            } else if(!hero||attack<0) {
                Vector2 tip=attack==0?hand+new Vector2(-3,-10):attack==1?hand+new Vector2(8,0):hand+new Vector2(2,9);
                if(hero) {hand=new Vector2(11,24);tip=new Vector2(8,33);}
                Limb(q,hand,tip,boss?1.75f:1.0f,steel);
                Line(q,hand,tip,.35f,light);
                Vector2 d=(tip-hand).normalized,n=new Vector2(-d.y,d.x);
                Line(q,hand-n*2.5f,hand+n*2.5f,.66f,gold);
            }
            if(c.a>.9f&&c!=edge) {
                float grain=.95f+.10f*Mathf.Repeat(Mathf.Sin(p.x*63.7f+p.y*31.1f)*193.7f,1);
                c=new Color(c.r*grain,c.g*grain,c.b*grain,1);
            }
            return c;
        }
        public static Sprite Arrow=>PrototypeArt.Make("v061_arrow",64,64,(x,y)=>{
            float dy=Mathf.Abs(y-31.5f);
            if(x>=48&&x<=60&&dy<=(60-x)*.43f)return y>31?Hex("E8E1CC"):Hex("859AA6");
            if(x>=6&&x<=49&&dy<1.6f)return Hex("AD8754");
            if(x>=4&&x<=17&&dy<4.5f-(x-4)*.16f)return Hex("CFD7BB");
            return Color.clear;
        });
        public static Sprite Angel=>PrototypeArt.Make("v061_angel_marble",128,128,(x,y)=>{
            Vector2 p=new Vector2((x-63.5f)/63.5f,(y-63.5f)/63.5f);
            float ax=Mathf.Abs(p.x);Color c=Color.clear;
            Color shadow=Hex("536D77"),mid=Hex("A7C4C6"),light=Hex("E3E9DD");
            for(int k=0;k<9;k++){
                Vector2 a=new Vector2(.16f+k*.038f,.26f+k*.026f),b=new Vector2(.88f-k*.035f,.79f-k*.14f);
                float d=Segment(new Vector2(ax,p.y),a,b);
                if(d<.078f)c=Color.Lerp(shadow,light,Mathf.Clamp01(.93f-d*9-p.x*.18f));
            }
            float robe=.15f+Mathf.Clamp01((.24f-p.y)/.95f)*.24f;
            if(p.y<.30f&&p.y>-.91f&&ax<robe){
                float fold=.5f+.5f*Mathf.Sin(p.x*34+p.y*3);
                c=Color.Lerp(shadow,light,.42f+.32f*fold-.16f*p.x);
            }
            if(Segment(p,new Vector2(-.15f,.19f),new Vector2(0,-.02f))<.085f||Segment(p,new Vector2(.15f,.19f),new Vector2(0,-.02f))<.085f)c=mid;
            if(new Vector2(p.x/.145f,(p.y-.43f)/.19f).sqrMagnitude<1)c=Color.Lerp(mid,light,.65f-p.x*1.9f);
            if(Mathf.Abs(Vector2.Distance(p,new Vector2(0,.47f))-.245f)<.017f&&p.y>.37f)c=Hex("E1C68D");
            if(Vector2.Distance(p,new Vector2(0,.04f))<.053f)c=Hex("C6FFDB");
            if(c.a>0){float n=.96f+.08f*Mathf.Repeat(Mathf.Sin(x*13.1f+y*39.2f)*123.7f,1);c=new Color(c.r*n,c.g*n,c.b*n,1);}
            return c;
        });
        public static Sprite Disc=>PrototypeArt.Make("v06_warning_disc",64,64,(x,y)=>new Vector2(x-31.5f,y-31.5f).magnitude<=31?Color.white:Color.clear);
        public static Sprite Outline=>PrototypeArt.Make("v06_warning_outline",64,64,(x,y)=>{float r=new Vector2(x-31.5f,y-31.5f).magnitude;return r<=31&&r>=28?Color.white:Color.clear;});
        public static Sprite HealingCross=>PrototypeArt.Make("v06_heal_cross",24,24,(x,y)=>((x>=9&&x<=14&&y>=3&&y<=20)||(y>=9&&y<=14&&x>=3&&x<=20))?Color.white:Color.clear);
    }
}
