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
        static Sprite Flame=>PrototypeArt.Make("v05_flame",40,56,(x,y)=>{
            float u=(x-19.5f)/19.5f,v=y/55f;
            float center=.22f*Mathf.Sin(v*5)-.11f*v;
            float w=.76f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*v)),.75f)*(1-.40f*v);
            float d=Mathf.Abs(u-center);
            if(d>w||w<.01f)return Color.clear;
            float core=1-d/w;
            Color c=Color.Lerp(new Color(.95f,.12f,.018f),new Color(1,.94f,.49f),Mathf.Pow(core,1.4f)*(1-.5f*v));
            return Alpha(c,Mathf.Clamp01(core*5)*Mathf.Clamp01((1-v)*9));
        });
        public static Sprite Shard=>PrototypeArt.Make("v05_ice_shard",32,48,(x,y)=>{
            float u=(x-15.5f)/15.5f,v=(y-23.5f)/23.5f;
            float w=(1-Mathf.Abs(v))*.86f;
            if(Mathf.Abs(u)>w)return Color.clear;
            Color c=u<-.12f?new Color(.22f,.54f,.88f):u<.15f?new Color(.92f,1,1):new Color(.43f,.86f,1);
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
        public static Sprite ParticleArt(Element e,int variant)=>e==Element.Fire?Flame:e==Element.Ice?(variant%4==0?DungeonVisuals.Soft:Shard):BoltSprite(variant%4);
        public static Sprite EnergyArt(Element e)=>PrototypeArt.Make("v05_energy_"+e,80,80,(x,y)=>{
            float v=(y-39.5f)/38f;
            if(Mathf.Abs(v)>=1)return Color.clear;
            float edge=65-32*v*v, d=edge-x, envelope=1-v*v;
            if(e==Element.Fire) {
                float wave=Mathf.Abs(Mathf.Sin(v*21));
                float width=(12+16*wave)*envelope;
                float outer=edge+4*wave*envelope;
                d=outer-x;
                if(d<0||d>width)return Color.clear;
                Color c=Color.Lerp(new Color(.96f,.14f,.025f),new Color(1,.96f,.55f),Mathf.Clamp01(1-d/Mathf.Max(.01f,width)));
                return Alpha(c,Mathf.Clamp01((width-d)/3));
            }
            if(e==Element.Ice) {
                float t=Mathf.Repeat((v+1)*5,1),facet=1-Mathf.Abs(2*t-1);
                float width=(7+14*facet)*envelope;
                if(d< -4*facet*envelope||d>width)return Color.clear;
                return d<1.5f?new Color(.95f,1,1):d<width*.45f?new Color(.47f,.88f,1):new Color(.19f,.47f,.85f,.85f);
            }
            float z=Mathf.Sin(v*31)*3.5f+Mathf.Sin(v*65)*2;
            float line=Mathf.Abs(d-z),fork=Mathf.Abs(d-z-9*Mathf.Sin(v*15));
            if(line<1.25f)return new Color(1,.97f,1);
            if(line<4.5f)return new Color(.63f,.35f,1,(4.5f-line)/4);
            if(fork<1&&Mathf.Abs(v)<.84f)return new Color(.86f,.65f,1,.78f);
            return Color.clear;
        });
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
                for(int i=0;i<(special?3:2);i++) {
                    float k=i==0?-.18f:i==1?.18f:0;
                    Particle(parent,pos+(Vector3)(side*k),Flame,new Vector2(size*.62f,size*1.15f),(Vector3)(-dir*.75f+side*k)+Vector3.back*.55f,Color.white,.28f,angle-90+i*22,55,.30f);
                }
            } else if(e==Element.Ice) {
                for(int i=0;i<(special?4:3);i++) {
                    float k=(i-1)*.20f;
                    Particle(parent,pos+(Vector3)(side*k),Shard,new Vector2(size*.32f,size*.72f),(Vector3)(-dir*.45f+side*k*3),Color.white,.33f,angle-90+i*48,120+i*30,-.35f);
                }
            } else {
                Particle(parent,pos,BoltSprite((int)(Time.time*45)%4),new Vector2(size*1.7f,size*.72f),(Vector3)(-dir*.25f),Color.white,.13f,angle,0,.10f);
                if(special)Particle(parent,pos,BoltSprite(3),new Vector2(size*1.25f,size*.65f),Vector3.zero,Color.white,.11f,angle+65,0,0);
            }
        }
        public static void Impact(Transform parent,Vector2 p,Element e,bool special) {
            float size=special?1.4f:1f;
            Color c=Tint(e);
            DungeonVisuals.Burst(parent,p,c,size,.20f,true);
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
                Particle(parent,pos,e==Element.Fire?Flame:Shard,new Vector2(size*.32f,size*.62f),
                    (Vector3)(dir*(e==Element.Fire?2.8f:3.5f))+Vector3.back*.4f,Color.white,e==Element.Fire?.36f:.42f,a*Mathf.Rad2Deg-90,e==Element.Fire?35:175,-.30f);
            }
        }
        public static void Status(Transform enemy,float radius,Element e) {
            Vector3 p=enemy.position+new Vector3(Mathf.Sin(Time.time*11)*radius*.65f,0,-.24f);
            Particle(enemy,p,e==Element.Fire?Flame:Shard,new Vector2(.20f,.38f),Vector3.back*.6f,Color.white,.28f,0,45,-.12f);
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
