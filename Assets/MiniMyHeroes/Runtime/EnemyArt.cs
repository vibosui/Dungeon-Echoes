using UnityEngine;
namespace MiniMyHeroes {
    public static class EnemyArt {
        static Color Hex(string value){ColorUtility.TryParseHtmlString("#"+value,out var c);return c;}
        static float Segment(Vector2 p,Vector2 a,Vector2 b) {Vector2 d=b-a;return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude)));}
        public static Sprite Frame(EnemyKind kind,bool moving,int frame) => kind==EnemyKind.Boss?Guardian(moving,frame,-1,Element.None):Make(kind,moving,Mathf.Abs(frame)%(moving?8:4),-1,false);
        public static Sprite Attack(EnemyKind kind,int phase)=>kind==EnemyKind.Boss?Guardian(false,0,phase,Element.None):Make(kind,false,0,Mathf.Clamp(phase,0,3),false);
        public static Sprite Hero(bool moving,int frame,int attack=-1)=>Make(EnemyKind.Melee,moving,Mathf.Abs(frame)%(moving?8:4),attack,true);
        static Sprite Make(EnemyKind kind,bool moving,int f,int attack,bool hero) {
            int n=hero?112:72;
            return PrototypeArt.Make("v07_actor_"+kind+"_"+moving+"_"+f+"_"+attack+"_"+hero,n,n,(x,y)=>Pixel(kind,new Vector2((x+.5f)/n*40,(n-y-.5f)/n*40),moving,f,attack,hero));
        }
        static Color Pixel(EnemyKind kind,Vector2 p,bool moving,int f,int attack,bool hero) {
            bool boss=kind==EnemyKind.Boss, archer=kind==EnemyKind.Shooter;
            Color edge=Hex("171A25"),dark=Hex(hero?"33262E":boss?"40202E":archer?"2B4135":"343D34");
            Color main=Hex(hero?"8C263C":boss?"803548":archer?"54754D":"657D64");
            Color steel=Hex(hero?"CFCDD1":boss?"A96764":archer?"9CA87D":"A5B0A0");
            Color gold=Hex(boss?"DB9B58":"C8A465"),light=Hex(boss?"F3BA9B":"E1E4D9"),eye=Hex(boss?"FFCE67":archer?"D7E9A1":"EAF5FF");
            Color c=Color.clear;
            float bob=moving?Mathf.Abs(Mathf.Sin(f*Mathf.PI/4))*.85f:Mathf.Sin(f*Mathf.PI/2)*.28f, stride=moving?Mathf.Sin(f*Mathf.PI/4)*2.5f:0;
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
            if(hero){Limb(q,new Vector2(16,3),new Vector2(11,1),1.6f,main);Line(q,new Vector2(16,3),new Vector2(9,4),.7f,main);Line(q,new Vector2(16,14),new Vector2(18,23),.65f,gold);Line(q,new Vector2(23,14),new Vector2(18,23),.65f,gold);Limb(q,new Vector2(19,25),new Vector2(20,32),2.0f,main);Line(q,new Vector2(20,26),new Vector2(20,32),.38f,gold);}
            Vector2 shoulder=new Vector2(25,16),hand=attack==0?new Vector2(23,11):attack==1?new Vector2(28,12):attack==2?new Vector2(32,18):attack==3?new Vector2(28,23):new Vector2(27,22);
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
        // Distinct faceted armour geometry per elemental phase, not just a tint on the normal sprite.
        static readonly System.Collections.Generic.Dictionary<string,Sprite> guardianCache=new System.Collections.Generic.Dictionary<string,Sprite>();
        public static Sprite Guardian(bool moving,int frame,int attack,Element element) {
            if(attack>=0)moving=false;
            int f=attack>=0?0:Mathf.Abs(frame)%(moving?8:4);
            string key="v072_guardian_"+moving+"_"+f+"_"+attack+"_"+element;
            if(guardianCache.TryGetValue(key,out var existing)&&existing!=null)return existing;
            var canvas=new GuardianRaster(256);
            DrawGuardian(canvas,moving,f,attack,element);
            var sprite=PrototypeArt.Make(key,256,256,(x,y)=>canvas.Pixels[y*256+x]);
            sprite.texture.filterMode=FilterMode.Bilinear;
            guardianCache[key]=sprite;return sprite;
        }
        public static System.Collections.IEnumerator PrewarmGuardian(Element e){
            for(int k=0;k<4;k++){Guardian(false,k,-1,e);yield return null;}
            for(int k=0;k<8;k++){Guardian(true,k,-1,e);yield return null;}
            for(int k=0;k<4;k++){Guardian(false,0,k,e);yield return null;}
        }
        static void DrawGuardian(GuardianRaster canvas,bool moving,int f,int attack,Element element){
            Color iron=Hex("241E2A"),red=Hex("8A2638"),gold=Hex("B88750"),silver=Hex("B2A29C");
            Color energy=element==Element.None?new Color(1,.23f,.22f):ElementalVfx.Tint(element);
            Color shell=element==Element.None?red:element==Element.Fire?Hex("34272A"):element==Element.Ice?Hex("6D9AB3"):Hex("26213F");
            if(element==Element.Fire){red=Hex("51231E");gold=Hex("BE6030");silver=Hex("D69457");}
            else if(element==Element.Ice){red=Hex("243C61");gold=Hex("A2D9E7");silver=Hex("DDF4FF");}
            else if(element==Element.Lightning){red=Hex("4C286E");gold=Hex("7658B7");silver=Hex("9B83E9");}
            float stride=moving?Mathf.Sin(f*Mathf.PI/4)*2:0;
            float bob=moving?Mathf.Abs(Mathf.Sin(f*Mathf.PI/4))*.7f:Mathf.Sin(f*Mathf.PI/2)*.25f;
            Vector2 offset=Vector2.up*bob;
            void Poly(Vector2 at,Color col,params Vector2[] pts){canvas.Polygon(pts,at,col,iron,silver);}
            Vector2 V(float x,float y)=>new Vector2(x,y);
            void L(Vector2 a,Vector2 b,float w,Color col){canvas.Line(a+offset,b+offset,w,col);}
            if(element==Element.Fire){
                // Burning mantle, huge curved horns and exposed magma torso.
                Poly(offset,Hex("652C20"),V(10,11),V(2,7),V(5,18),V(-3,25),V(7,24),V(0,38),V(12,31),V(20,37),V(29,29),V(39,37),V(35,23),V(43,16),V(31,11));
                Poly(offset,Hex("D44915"),V(8,13),V(2,10),V(6,20),V(2,29),V(10,25),V(6,35),V(14,28));
                Poly(offset,Hex("D44915"),V(31,12),V(39,9),V(35,19),V(42,25),V(33,23),V(37,34),V(27,28));
            }else if(element==Element.Ice){
                // Long royal frost cape and massive shoulder crystal pauldrons.
                Poly(offset,Hex("1F3E60"),V(8,10),V(31,10),V(43,37),V(31,34),V(26,43),V(20,37),V(11,43),V(-2,37));
                Poly(offset,Hex("81B9D1"),V(7,18),V(2,2),V(10,7),V(14,0),V(17,13),V(13,19));
                Poly(offset,Hex("9CD6E8"),V(25,14),V(28,0),V(32,7),V(39,-4),V(39,15),V(33,21));
            }else if(element==Element.Lightning){
                // Torn spectral mantle, separated lightning fins.
                Poly(offset,Hex("4A266E"),V(10,10),V(1,14),V(9,19),V(-4,31),V(8,27),V(2,41),V(16,32),V(20,40),V(27,30),V(40,42),V(34,26),V(46,29),V(35,18),V(30,11));
                Poly(offset,Hex("6C3EB3"),V(5,15),V(-3,3),V(4,8),V(3,-3),V(13,12));
                Poly(offset,Hex("6C3EB3"),V(29,12),V(36,-3),V(36,7),V(44,3),V(36,17));
            }else Poly(offset,red,V(11,11),V(28,11),V(36,35),V(29,32),V(25,37),V(21,32),V(17,36),V(13,31),V(4,35));
            Poly(offset,Color.Lerp(red,iron,.56f),V(12,14),V(17,18),V(13,31),V(7,33));
            Poly(offset,Color.Lerp(red,iron,.36f),V(24,15),V(30,16),V(33,33),V(25,30));
            Poly(Vector2.zero,iron,V(12,25),V(18,25),V(18-stride,34),V(16-stride,38),V(9-stride,38),V(10-stride,34));
            Poly(Vector2.zero,iron,V(22,25),V(28,25),V(29+stride,34),V(32+stride,38),V(24+stride,38),V(22+stride,34));
            Poly(Vector2.zero,shell,V(11-stride,31),V(17-stride,30),V(16-stride,36),V(10-stride,36));
            Poly(Vector2.zero,shell,V(23+stride,30),V(29+stride,31),V(30+stride,36),V(24+stride,36));
            Poly(offset,shell,V(11,13),V(28,13),V(30,21),V(25,27),V(20,29),V(14,26),V(9,21));
            Poly(offset,iron,V(14,14),V(20,17),V(26,14),V(25,22),V(20,25),V(15,22));
            Poly(offset,Color.Lerp(shell,silver,.37f),V(11,14),V(19,17),V(15,20),V(10,19));
            Poly(offset,Color.Lerp(shell,silver,.26f),V(21,17),V(28,14),V(29,19),V(25,21));
            Poly(offset,gold,V(19,16),V(22,19),V(20,24),V(18,20));
            L(V(12,17),V(16,19),.28f,energy);L(V(28,17),V(24,19),.28f,energy);
            for(int k=0;k<3;k++){float y=22+k*1.4f;L(V(14,y),V(19,y+1),.17f,gold);L(V(26,y),V(21,y+1),.17f,gold);}
            Poly(offset,iron,V(12,25),V(18,25),V(19,30),V(15,32),V(11,29));
            Poly(offset,iron,V(22,25),V(28,25),V(29,29),V(25,32),V(21,30));
            Poly(offset,red,V(18,25),V(22,25),V(23,33),V(20,35),V(17,32));
            L(V(20,26),V(20,33),.25f,gold);
            Poly(offset,energy,V(20,18),V(21,20),V(20,22),V(19,20));
            Poly(offset,shell,V(15,4),V(23,3),V(27,8),V(24,14),V(20,16),V(15,13),V(12,8));
            Poly(offset,iron,V(14,8),V(20,10),V(26,8),V(23,13),V(20,15),V(17,12));
            Poly(offset,Color.Lerp(shell,silver,.48f),V(15,4),V(20,3),V(20,8),V(15,7));
            Poly(offset,gold,V(20,4),V(21.1f,8),V(20,13),V(18.9f,8));
            L(V(15,9),V(18.7f,10),.43f,energy);L(V(21,10),V(24.6f,9),.43f,energy);
            L(V(17,11),V(18,13),.20f,silver);L(V(23,11),V(22,13),.20f,silver);
            Poly(offset,gold,V(14,8),V(9,5),V(8,0),V(11,4),V(16,5));
            Poly(offset,gold,V(24,5),V(29,4),V(32,0),V(30,7),V(26,9));
            Poly(offset,shell,V(8,10),V(14,11),V(16,15),V(11,19),V(5,17),V(4,8),V(8,13));
            Poly(offset,shell,V(26,11),V(33,10),V(36,5),V(35,17),V(30,20),V(25,16));
            Poly(offset,Color.Lerp(shell,silver,.35f),V(5,9),V(9,13),V(14,12),V(11,15),V(6,15));
            Poly(offset,Color.Lerp(shell,silver,.35f),V(26,12),V(32,11),V(35,7),V(33,15),V(29,17));
            L(V(6,16),V(11,18),.24f,gold);L(V(29,19),V(34,16),.24f,gold);
            Poly(offset,iron,V(6,18),V(12,18),V(13,24),V(9,27),V(5,25));
            Poly(offset,shell,V(5,22),V(12,22),V(11,27),V(8,28),V(4,25));
            float handX=attack==0?30:attack==1?32:attack==2?33:attack==3?30:31,handY=attack==0?13:attack==1?11:attack==2?18:attack==3?24:23;
            Poly(offset,iron,V(29,18),V(34,17),V(handX+2,handY+2),V(handX-2,handY+2),V(27,21));
            Vector2 hand=V(handX,handY),tip=attack==0?V(37,-4):attack==1?V(44,2):attack==2?V(46,18):attack==3?V(42,38):V(37,41);
            Vector2 d=(tip-hand).normalized,n=new Vector2(-d.y,d.x);
            Poly(offset,gold,hand-n*3.3f-d*.6f,hand+n*3.3f-d*.6f,hand+n*2.7f+d*.7f,hand-n*2.7f+d*.7f);
            Poly(offset,iron,hand-n*2.35f,hand+n*2.35f,tip+n*1.65f-d*2.2f,tip,tip-n*1.65f-d*2.2f);
            Poly(offset,Color.Lerp(shell,silver,.42f),hand-n*1.85f,hand,tip,tip-n*1.15f-d*2);
            L(hand-n*1.8f,tip-d*2-n*1.05f,.24f,silver);
            if(element==Element.Fire){
                for(int k=0;k<5;k++){float u=(k+.5f)/5;Vector2 m=Vector2.Lerp(hand,tip,u);
                    Poly(offset,Hex("F86C20"),m-n*2,m-n*4-d*2,m-n*3+d*3,m-d*2);
                    Poly(offset,Hex("FFCD66"),m+n*1.5f,m+n*3.5f+d*2,m+d*2);}
                L(hand,tip-d*.7f,.62f,Hex("FFF0A0"));
            } else if(element==Element.Ice){
                Poly(offset,Hex("BDEEFF"),hand-n*2.5f,hand+n*2.5f,tip+n*2.1f-d*3,tip,tip-n*2.1f-d*3);
                Poly(offset,Hex("347FAA"),hand,hand+n*2.5f,tip+n*2.1f-d*3,tip);
                for(int k=1;k<=3;k++){Vector2 m=Vector2.Lerp(hand,tip,k*.23f);Poly(offset,Hex("8CE8FF"),m-n*2,m-n*4+d*2,m+d*2);}
                L(hand,tip,.46f,Color.white);
            } else if(element==Element.Lightning){
                Vector2 prev=hand;
                for(int k=1;k<=7;k++){Vector2 m=Vector2.Lerp(hand,tip,k/7f)+n*(k%2==0?-1.4f:1.4f);L(prev,m,.72f,Hex("9459F4"));L(prev,m,.25f,Hex("F5DFFF"));prev=m;}
            }else L(hand+d,tip-d*1.8f,.38f,energy);
            for(int z=2;z<10;z+=2){Vector2 m=hand+d*z;L(m-n*.8f,m+d*.65f,.21f,energy);}
            if(element!=Element.None){
                // Element-dependent silhouette: ice crystals, flame horns or lightning spines.
                for(int k=0;k<3;k++){
                    float xx=5+k*2.5f,yy=12+k*1.2f;
                    Vector2 a=V(xx,yy),b=element==Element.Ice?V(xx-1,yy-5):element==Element.Fire?V(xx-2,yy-4):V(xx-3,yy-2);
                    Poly(offset,energy,a+V(-1,1),a+V(1,1),b);
                    a=V(34-k*2,yy);b=element==Element.Ice?V(a.x+1,yy-5):V(a.x+2,yy-4);
                    Poly(offset,energy,a+V(-1,1),a+V(1,1),b);
                }
                L(V(13,21),V(17,24),.38f,energy);L(V(27,21),V(23,24),.38f,energy);
                if(element==Element.Fire) {
                    Poly(offset,Hex("2A1B20"),V(14,7),V(8,4),V(5,-4),V(10,-1),V(13,4),V(18,5));
                    Poly(offset,Hex("2A1B20"),V(23,5),V(29,2),V(34,-4),V(34,2),V(30,8));
                    L(V(8,-1),V(12,5),.5f,Hex("FF902C"));L(V(33,-2),V(29,5),.5f,Hex("FF902C"));
                    for(int k=0;k<4;k++){float yy=16+k*2.4f;L(V(12,yy),V(17,yy+1),.42f,Hex("FF651A"));L(V(28,yy),V(23,yy+1),.42f,Hex("FF651A"));}
                    Poly(offset,energy,V(9,8),V(6,2),V(9,3),V(7,-3),V(12,3),V(12,8));
                    Poly(offset,energy,V(28,8),V(30,3),V(34,-3),V(32,4),V(35,3),V(32,10));
                    L(V(16,16),V(19,20),.3f,energy);L(V(19,20),V(17,23),.3f,energy);
                } else if(element==Element.Ice) {
                    Poly(offset,Hex("B7E5F2"),V(13,6),V(11,-2),V(17,1),V(20,-5),V(23,1),V(29,-2),V(27,6),V(20,8));
                    Poly(offset,Hex("477C9E"),V(20,-5),V(23,1),V(20,8));
                    Poly(offset,Hex("B4E9FF"),V(7,19),V(2,10),V(11,14),V(14,20));
                    Poly(offset,Hex("B4E9FF"),V(28,17),V(37,8),V(37,18),V(31,22));
                    Poly(offset,energy,V(15,5),V(17,-3),V(20,4));Poly(offset,energy,V(20,4),V(23,-4),V(25,6));
                    Poly(offset,Color.Lerp(energy,Color.white,.68f),V(5,14),V(1,5),V(8,12));
                    Poly(offset,Color.Lerp(energy,Color.white,.68f),V(31,12),V(39,3),V(35,15));
                } else {
                    // Visor and crown replaced by a dark, almost featureless mask.
                    Poly(offset,Hex("17132B"),V(15,5),V(20,1),V(25,5),V(25,11),V(20,15),V(15,11));
                    L(V(16,9),V(19,10),.4f,Hex("E2B5FF"));L(V(21,10),V(24,9),.4f,Hex("E2B5FF"));
                    L(V(18,14),V(21,17),.35f,Hex("BA86FF"));L(V(21,17),V(18,21),.35f,Hex("BA86FF"));L(V(18,21),V(23,24),.35f,Hex("BA86FF"));
                    Poly(offset,Color.Lerp(iron,energy,.65f),V(6,17),V(1,5),V(8,11),V(10,3),V(13,15));
                    Poly(offset,Color.Lerp(iron,energy,.65f),V(29,14),V(33,3),V(34,10),V(40,5),V(35,18));
                    L(V(16,16),V(22,19),.3f,energy);L(V(22,19),V(18,23),.3f,energy);
                }
            }
        }
        public static Sprite Arrow=>PrototypeArt.Make("v061_arrow",64,64,(x,y)=>{
            float dy=Mathf.Abs(y-31.5f);
            if(x>=48&&x<=60&&dy<=(60-x)*.43f)return y>31?Hex("E8E1CC"):Hex("859AA6");
            if(x>=6&&x<=49&&dy<1.6f)return Hex("AD8754");
            if(x>=4&&x<=17&&dy<4.5f-(x-4)*.16f)return Hex("CFD7BB");
            return Color.clear;
        });
        public static Sprite Angel=>PrototypeArt.Make("v071_angel_marble",256,256,(x,y)=>{
            Vector2 p=new Vector2((x-127.5f)/127.5f,(y-127.5f)/127.5f);
            float ax=Mathf.Abs(p.x);Color c=Color.clear;
            Color shadow=Hex("536D77"),mid=Hex("A7C4C6"),light=Hex("E3E9DD");
            for(int k=0;k<15;k++){
                Vector2 a=new Vector2(.13f+k*.027f,.27f+k*.013f),b=new Vector2(.94f-k*.021f,.86f-k*.087f);
                float d=Segment(new Vector2(ax,p.y),a,b);
                if(d<.054f)c=Color.Lerp(shadow,light,Mathf.Clamp01(.98f-d*13-p.x*.18f));
            }
            float robe=.15f+Mathf.Clamp01((.24f-p.y)/.95f)*.24f;
            if(p.y<.30f&&p.y>-.91f&&ax<robe){
                float fold=.5f+.5f*Mathf.Sin(p.x*46+p.y*5+.4f*Mathf.Sin(p.y*9));
                c=Color.Lerp(shadow,light,.42f+.32f*fold-.16f*p.x);
            }
            if(Segment(p,new Vector2(-.15f,.19f),new Vector2(0,-.02f))<.085f||Segment(p,new Vector2(.15f,.19f),new Vector2(0,-.02f))<.085f)c=mid;
            if(new Vector2(p.x/.145f,(p.y-.43f)/.19f).sqrMagnitude<1)c=Color.Lerp(mid,light,.65f-p.x*1.9f);
            if(Mathf.Abs(Vector2.Distance(p,new Vector2(0,.47f))-.245f)<.017f&&p.y>.37f)c=Hex("E1C68D");
            if(Vector2.Distance(p,new Vector2(0,.04f))<.053f)c=Hex("C6FFDB");
            if(Mathf.Abs(p.y-.26f)<.013f&&ax<.13f)c=Hex("D5B785");
            if(p.y>.39f&&p.y<.44f&&Mathf.Abs(ax-.052f)<.017f)c=shadow;
            if(p.y>.45f&&p.y<.62f&&ax<.16f&&ax>.085f+.03f*Mathf.Cos(p.y*30))c=Color.Lerp(shadow,mid,.65f);
            if(p.y<.20f&&p.y>-.30f&&Mathf.Abs(ax-(.07f+.12f*(.20f-p.y)))<.009f)c=Hex("D6C39C");
            if(Mathf.Abs(p.y+.65f)<.012f&&ax<robe*.88f)c=Color.Lerp(mid,light,.5f);
            if(Mathf.Abs(p.y+.86f)<.016f&&ax<.32f)c=Hex("D5B785");
            if(c.a>0){float n=.96f+.08f*Mathf.Repeat(Mathf.Sin(x*13.1f+y*39.2f)*123.7f,1);c=new Color(c.r*n,c.g*n,c.b*n,1);}
            return c;
        });
        public static Sprite Disc=>PrototypeArt.Make("v06_warning_disc",64,64,(x,y)=>new Vector2(x-31.5f,y-31.5f).magnitude<=31?Color.white:Color.clear);
        public static Sprite Outline=>PrototypeArt.Make("v06_warning_outline",64,64,(x,y)=>{float r=new Vector2(x-31.5f,y-31.5f).magnitude;return r<=31&&r>=28?Color.white:Color.clear;});
        public static Sprite HealingCross=>PrototypeArt.Make("v06_heal_cross",24,24,(x,y)=>((x>=9&&x<=14&&y>=3&&y<=20)||(y>=9&&y<=14&&x>=3&&x<=20))?Color.white:Color.clear);
    }
}
