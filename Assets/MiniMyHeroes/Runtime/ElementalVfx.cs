using UnityEngine;
namespace MiniMyHeroes {
    // All sprites are procedural and cached. Effects never apply damage.
    public sealed class ElementalVfx : MonoBehaviour {
        SpriteRenderer art;
        Vector3 velocity;
        Vector2 initialSize;
        Color tint;
        float life,age,spin,growth;
        public static Color Tint(Element e)=>e==Element.Fire?new Color(1,.39f,.10f):e==Element.Ice?new Color(.30f,.78f,1):e==Element.Lightning?new Color(.73f,.43f,1):Color.white;
        static Color Alpha(Color c,float a){c.a=Mathf.Clamp01(a);return c;}
        // Pointed, irregular flame tongues; small embers carry the motion instead of long oval sprites.
        static Sprite Flame=>PrototypeArt.Make("v06_flame",48,48,(x,y)=>{
            float u=(x-23.5f)/23.5f,v=y/47f;
            float left=-.62f*(1-v)+.18f*Mathf.Sin(v*8)-.12f*v;
            float right=.68f*(1-v)+.12f*Mathf.Sin(v*12)+.12f*v;
            float tip=.18f+.72f*(1-Mathf.Abs(u)*1.16f);
            if(v>tip||u<left||u>right||v<.04f)return Color.clear;
            float core=Mathf.Clamp01(1-Mathf.Abs(u-.04f)*2.7f-v*.62f);
            if(v>.53f&&Mathf.Abs(u+.17f)<.07f&&v<.81f)return Color.clear;
            Color c=Color.Lerp(new Color(.96f,.12f,.025f),new Color(1,.93f,.46f),core);
            return Alpha(c,Mathf.Clamp01(Mathf.Min(u-left,right-u)*10));
        });
        public static Sprite Ember=>PrototypeArt.Make("v06_ember",24,24,(x,y)=>{
            float u=Mathf.Abs(x-11.5f),v=Mathf.Abs(y-11.5f);
            float d=u+v*.75f;
            if(d>8)return Color.clear;
            return d<2.8f?new Color(1,1,.75f):d<5?new Color(1,.61f,.14f):new Color(.98f,.20f,.035f,.68f);
        });
        static Sprite Frost=>PrototypeArt.Make("v06_frost",40,40,(x,y)=>{
            float u=x-19.5f,v=y-19.5f,r=Mathf.Sqrt(u*u+v*v);
            if(r>18||r<2)return Color.clear;
            float a=Mathf.Atan2(v,u);
            float spoke=Mathf.Abs(Mathf.Sin(a*3))*r;
            bool twig=Mathf.Abs(r-10)<1.2f&&spoke<4.5f;
            if(spoke<.95f||twig)return new Color(.79f,.96f,1,1-r/28f);
            return Color.clear;
        });
        public static Sprite Shard=>PrototypeArt.Make("v061_ice_shard",32,48,(x,y)=>{
            float u=(x-15.5f)/15.5f,v=(y-23.5f)/23.5f;
            float w=(v>.30f?(1-v)*1.1f:v<-.52f?(v+1)*1.35f:.62f+.11f*v);
            if(Mathf.Abs(u)>w)return Color.clear;
            Color c=u<-.12f?new Color(.12f,.37f,.69f):u<.13f?new Color(.94f,1,1):new Color(.42f,.83f,.99f);
            if(v>.29f)c=Color.Lerp(c,Color.white,.42f);
            if(v<-.50f)c=Color.Lerp(c,new Color(.14f,.37f,.66f),.45f);
            if(Mathf.Abs(u)>w-.065f)c=new Color(.80f,.97f,1);
            return c;
        });
        static Sprite BoltSprite(int variant)=>PrototypeArt.Make("v05_bolt_"+variant,64,40,(x,y)=>{
            float u=x/63f;
            float path=20+Mathf.Sin(u*18+variant)*4+Mathf.Sin(u*39+variant*2)*2.7f;
            float d=Mathf.Abs(y-path);
            float branch= u>.34f&&u<.72f?Mathf.Abs(y-(path+(u-.34f)*(variant%2==0?35:-35))):100;
            if(d<1.2f)return new Color(.99f,.96f,1,1);
            if(branch<.9f)return new Color(.80f,.57f,1,.92f);
            if(d<3.8f)return new Color(.60f,.32f,1,Mathf.Clamp01((3.8f-d)/3));
            return Color.clear;
        });
        public static Sprite ParticleArt(Element e,int variant)=>e==Element.Fire?(variant%5==0?Flame:Ember):e==Element.Ice?(variant%4==0?DungeonVisuals.Soft:variant%4==1?Frost:Shard):BoltSprite(variant%4);
        // A single centered 80x80 canvas for every element. Head, outline and ghost share
        // the same coordinate system, scale, pivot, travel direction and gameplay-plane elevation.
        public static Sprite EnergyArt(Element e)=>PrototypeArt.Make("v06_energy_"+e,80,80,(x,y)=>{
            float v=(y-39.5f)/38f, av=Mathf.Abs(v);
            if(av>=1)return Color.clear;
            float envelope=1-v*v;
            float edge=52-26*v*v, d=edge-x;
            if(e==Element.None) {
                float w=9*envelope;
                if(d<0||d>w)return Color.clear;
                return new Color(.85f,.95f,1,d<1.8f?1:.6f*(1-d/Mathf.Max(.01f,w)));
            }
            if(e==Element.Fire) {
                float tooth=1-Mathf.Abs(Mathf.Repeat((v+1)*7,1)*2-1);
                float outer=edge+2.2f*tooth*envelope;
                d=outer-x;
                float w=(7+9*tooth)*envelope;
                if(d<0||d>w)return Color.clear;
                float heat=Mathf.Clamp01(1-d/Mathf.Max(.01f,w));
                Color col=heat>.72f?new Color(1,.97f,.66f):Color.Lerp(new Color(.89f,.11f,.02f),new Color(1,.64f,.16f),heat/.72f);
                return Alpha(col,Mathf.Clamp01((w-d)*.8f));
            }
            if(e==Element.Ice) {
                float facet=1-Mathf.Abs(Mathf.Repeat((v+1)*6,1)*2-1);
                float w=(7+9*facet)*envelope;
                if(d<-2*facet*envelope||d>w)return Color.clear;
                return d<1.6f?new Color(.96f,1,1):d<w*.46f?new Color(.53f,.91f,1):new Color(.18f,.49f,.89f,.87f);
            }
            // Keep the jagged electrical core and branches from v0.5, with the same centered crescent.
            float z=(Mathf.Sin(v*31)*3.5f+Mathf.Sin(v*65)*2)*envelope;
            float line=Mathf.Abs(d-z),fork=Mathf.Abs(d-z-7*Mathf.Sin(v*15)*envelope);
            if(line<1.25f)return new Color(1,.97f,1);
            if(line<4.5f)return new Color(.63f,.35f,1,(4.5f-line)/4);
            if(fork<1&&av<.84f)return new Color(.86f,.65f,1,.78f);
            return Color.clear;
        });
        public const float FlightElevation=.20f;
        public static void FlightGhost(Transform parent,Vector2 p,Vector2 dir,Element element,Vector2 size,Sprite artwork=null) {
            float angle=Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg;
            Particle(parent,(Vector3)p+Vector3.back*FlightElevation,artwork!=null?artwork:EnergyArt(element),size,Vector3.zero,new Color(1,1,1,.27f),.12f,angle,0,0,123);
        }
        static void Particle(Transform parent,Vector3 pos,Sprite sprite,Vector2 size,Vector3 velocity,Color c,float life,float angle,float spin,float growth,int order=132) {
            if(parent==null)return;
            var go=PrototypeArt.Shape("Elemental effect",parent,pos,size,sprite,c,order);
            go.transform.position=pos;
            go.transform.rotation=Quaternion.Euler(0,0,angle);
            var fx=go.AddComponent<ElementalVfx>();fx.art=go.GetComponent<SpriteRenderer>();fx.initialSize=size;fx.velocity=velocity;fx.tint=c;fx.life=life;fx.spin=spin;fx.growth=growth;
        }
        public static void Trail(Transform parent,Vector2 p,Vector2 direction,Element e,float size,bool special) {
            if(e==Element.None)return;
            Vector2 dir=direction.normalized, side=new Vector2(-dir.y,dir.x);
            Vector3 pos=(Vector3)p+Vector3.back*.26f;
            float angle=Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg;
            if(e==Element.Fire) {
                // Tight flame crown on the sword tip and tiny sparks shedding backwards.
                Particle(parent,pos,Flame,Vector2.one*size*.83f,(Vector3)(-dir*.38f),Color.white,.18f,angle-90,0,-.45f);
                Particle(parent,pos,DungeonVisuals.Soft,Vector2.one*size*1.5f,Vector3.zero,new Color(1,.32f,.05f,.40f),.13f,0,0,.3f,125);
                for(int i=0;i<(special?7:5);i++) {
                    float k=(i-(special?3:2))*.09f;
                    float scale=size*(i%2==0?.14f:.21f);
                    Particle(parent,pos+(Vector3)(side*k),Ember,Vector2.one*scale,
                        (Vector3)(-dir*(.6f+i*.23f)+side*k*4)+Vector3.back*.35f,Color.white,.28f+i*.025f,angle+i*53,110,-.52f);
                }
            } else if(e==Element.Ice) {
                // Short hard-edged splinters and snowflake highlights attached to the swing.
                for(int i=0;i<(special?6:4);i++) {
                    float k=(i-1)*.11f;
                    Particle(parent,pos+(Vector3)(side*k),Shard,new Vector2(size*.22f,size*.50f),
                        (Vector3)(-dir*.55f+side*k*5),Color.white,.24f+i*.03f,angle-90+i*41,90+i*23,-.42f);
                }
                Particle(parent,pos,Frost,Vector2.one*size*(special?1.0f:.64f),Vector3.zero,Color.white,.23f,angle,70,.15f);
                Particle(parent,pos,DungeonVisuals.Soft,Vector2.one*size*1.35f,Vector3.zero,new Color(.35f,.79f,1,.31f),.17f,0,0,.4f,125);
            } else {
                Particle(parent,pos,BoltSprite((int)(Time.time*45)%4),new Vector2(size*1.7f,size*.72f),(Vector3)(-dir*.25f),Color.white,.13f,angle,0,.10f);
                if(special)Particle(parent,pos,BoltSprite(3),new Vector2(size*1.25f,size*.65f),Vector3.zero,Color.white,.11f,angle+65,0,0);
            }
        }
        public static void Impact(Transform parent,Vector2 p,Element e,bool special) {
            float size=special?1.4f:1f;
            Color c=Tint(e);
            if(e==Element.Ice){
                Particle(parent,(Vector3)p+Vector3.back*.22f,Frost,Vector2.one*size*1.8f,Vector3.zero,new Color(.75f,.95f,1,.9f),.32f,0,65,.3f,129);
                Particle(parent,p,DungeonVisuals.Soft,Vector2.one*size*1.7f,Vector3.zero,new Color(.36f,.78f,1,.55f),.23f,0,0,.35f,126);
            }else DungeonVisuals.Burst(parent,p,c,size,.20f,true);
            if(e==Element.Lightning) {
                for(int i=0;i<(special?5:3);i++) {
                    float a=i*2.39996f;
                    Vector2 dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                    Bolt(parent,p,p+dir*size*.75f,.13f,false);
                }
                return;
            }
            int count=special?10:6;
            for(int i=0;i<count;i++) {
                float a=2*Mathf.PI*i/count+.21f;Vector2 dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                Vector3 pos=(Vector3)(p+dir*.12f)+Vector3.back*.22f;
                if(e==Element.Fire) {
                    Particle(parent,pos,Ember,Vector2.one*size*(i%3==0?.21f:.12f),
                        (Vector3)(dir*(2.2f+i%3*.45f))+Vector3.back*.5f,Color.white,.31f,a*Mathf.Rad2Deg,145,-.54f);
                    if(i%3==0)Particle(parent,pos,Flame,Vector2.one*size*.48f,(Vector3)(dir*1.15f),Color.white,.16f,a*Mathf.Rad2Deg-90,0,-.45f);
                } else {
                    Particle(parent,pos,Shard,new Vector2(size*.23f,size*.49f),
                        (Vector3)(dir*(2.6f+i%3*.55f))+Vector3.back*.4f,Color.white,.36f,a*Mathf.Rad2Deg-90,175,-.42f);
                }
            }
            if(e==Element.Ice)Particle(parent,(Vector3)p+Vector3.back*.23f,Frost,Vector2.one*size*1.4f,Vector3.zero,Color.white,.26f,0,35,.3f);
        }
        public static void Status(Transform enemy,float radius,Element e) {
            Vector3 p=enemy.position+new Vector3(Mathf.Sin(Time.time*11)*radius*.65f,0,-.24f);
            Particle(enemy,p,e==Element.Fire?Ember:Shard,new Vector2(.15f,.23f),Vector3.back*.6f,Color.white,.28f,0,45,-.30f);
        }
        static void Segment(Transform parent,Vector2 a,Vector2 b,float life,float width,Color tint,int order) {
            Vector2 d=b-a;
            if(d.sqrMagnitude<.00001f)return;
            Particle(parent,(Vector3)((a+b)*.5f)+Vector3.back*.32f,PrototypeArt.Square,new Vector2(d.magnitude+.018f,width),Vector3.zero,tint,life,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,0,0,order);
        }
        public static void Bolt(Transform parent,Vector2 from,Vector2 to,float life,bool branches) {
            Vector2 d=to-from,side=new Vector2(-d.y,d.x).normalized;
            int n=Mathf.Clamp(Mathf.CeilToInt(d.magnitude*5),4,13);
            Vector2 last=from;
            for(int i=1;i<=n;i++) {
                float t=i/(float)n;
                Vector2 next=Vector2.Lerp(from,to,t)+side*(i==n?0:Mathf.Sin(i*2.43f+Time.time*23)*Mathf.Min(.23f,d.magnitude*.16f));
                Segment(parent,last,next,life,.105f,new Color(.59f,.30f,1,.72f),130);
                Segment(parent,last,next,life,.042f,new Color(.98f,.91f,1),133);
                if(branches&&i%3==0&&i<n) {
                    Vector2 end=next+d.normalized*.23f+side*(i%2==0?.32f:-.32f);
                    Segment(parent,next,end,life*.75f,.038f,new Color(.84f,.56f,1),132);
                }
                last=next;
            }
        }
        void Update() {
            age+=Time.deltaTime;
            float t=age/Mathf.Max(.01f,life);
            if(t>=1){Destroy(gameObject);return;}
            transform.position+=velocity*Time.deltaTime;
            transform.Rotate(0,0,spin*Time.deltaTime);
            float scale=Mathf.Max(.08f,1+growth*t);
            transform.localScale=new Vector3(initialSize.x*scale,initialSize.y*scale,1);
            art.color=Alpha(tint,tint.a*(1-t*t));
        }
    }
}
