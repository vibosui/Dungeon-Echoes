using UnityEngine;

namespace MiniMyHeroes {
    // Reusable, generated visual primitives. No gameplay colliders or external assets.
    public sealed class DungeonVisuals : MonoBehaviour {
        SpriteRenderer art;
        Color tint;
        float life,age,size;
        bool expand;
        public static Sprite Soft => PrototypeArt.Make("v04_soft",64,64,(x,y)=>{
            float r=new Vector2(x-31.5f,y-31.5f).magnitude/31f;
            float a=Mathf.Pow(Mathf.Clamp01(1-r),1.7f);
            return new Color(1,1,1,a);
        });
        public static Sprite Ring => PrototypeArt.Make("v04_ring",64,64,(x,y)=>{
            float r=new Vector2(x-31.5f,y-31.5f).magnitude/31f;
            float a=Mathf.Clamp01(1-Mathf.Abs(r-.80f)/.09f);
            return new Color(1,1,1,a);
        });
        public static SpriteRenderer Glow(Transform parent,Vector2 p,Color tint,float size,int order) {
            return PrototypeArt.Shape("Soft glow",parent,p,Vector2.one*size,Soft,tint,order).GetComponent<SpriteRenderer>();
        }
        public static void Shadow(Transform owner,float size) {
            var go=new GameObject("Contact shadow");go.transform.SetParent(owner,false);
            PrototypeArt.Visual(go,Soft,new Color(.015f,.018f,.035f,.86f),new Vector2(size*1.4f,size*.83f),-4);
            go.transform.localPosition=Vector3.forward*.012f;
        }
        public static SpriteRenderer Actor(Transform owner,Sprite sprite,Color color,float size,float lift,Quaternion rotation) {
            Shadow(owner,size);
            var go=new GameObject("Billboard — feet anchored");go.transform.SetParent(owner,false);
            var visual=PrototypeArt.Visual(go,sprite,color,Vector2.one*size,10);
            Pose(visual,rotation,lift);
            return visual;
        }
        public static void Pose(SpriteRenderer visual,Quaternion rotation,float lift) {
            visual.transform.rotation=rotation;
            visual.transform.localPosition=rotation*Vector3.up*lift;
            // All actor feet are in one encounter at a time; nearer feet draw above distant feet.
            float y=visual.transform.parent.position.y;
            float localY=y; float best=float.PositiveInfinity;
            for(int room=1;room<=DungeonGame.RoomCount;room++) {
                float d=Vector2.Distance(visual.transform.parent.position,DungeonLayout.Center(room));
                if(d<best){best=d;localY=y-DungeonLayout.Center(room).y;}
            }
            visual.sortingOrder=100+Mathf.RoundToInt(Mathf.Clamp(-localY*2,-12,12));
        }
        public static void Bullet(Transform owner,Vector2 dir,float radius,Color color) {
            var glow=new GameObject("Projectile halo");glow.transform.SetParent(owner,false);
            PrototypeArt.Visual(glow,Soft,new Color(color.r,color.g,color.b,.65f),Vector2.one*radius*5,112);
            var tail=new GameObject("Projectile tail");tail.transform.SetParent(owner,false);
            PrototypeArt.Visual(tail,Soft,new Color(color.r,color.g,color.b,.7f),new Vector2(radius*4,radius*1.5f),113);
            tail.transform.localPosition=-dir*radius*1.4f;
            tail.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
            var core=new GameObject("Projectile core");core.transform.SetParent(owner,false);
            PrototypeArt.Visual(core,PrototypeArt.Orb,Color.Lerp(color,Color.white,.42f),Vector2.one*radius*2,114);
        }
        public static void Burst(Transform parent,Vector2 pos,Color color,float size,float life,bool flash) {
            var g=PrototypeArt.Shape("Impact ring",parent,pos,Vector2.one*size,Ring,color,128);
            var fx=g.AddComponent<DungeonVisuals>();fx.art=g.GetComponent<SpriteRenderer>();fx.tint=color;fx.life=life;fx.size=size;fx.expand=true;
            if(flash) {
                var h=PrototypeArt.Shape("Element flash",parent,pos,Vector2.one*size*1.15f,Soft,Color.Lerp(color,Color.white,.3f),127);
                var f=h.AddComponent<DungeonVisuals>();f.art=h.GetComponent<SpriteRenderer>();f.tint=h.GetComponent<SpriteRenderer>().color;f.life=life*.65f;f.size=size*1.15f;f.expand=true;
            }
        }
        public static void Afterimage(Transform parent,Vector2 pos,Vector2 dir,float width,Color tint,Sprite sprite) {
            var g=PrototypeArt.Shape("Energy afterimage",parent,pos,Vector2.one*width,sprite,new Color(tint.r,tint.g,tint.b,.38f),123);
            g.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
            var fx=g.AddComponent<DungeonVisuals>();fx.art=g.GetComponent<SpriteRenderer>();fx.tint=fx.art.color;fx.life=.14f;fx.size=width;
        }
        void Update() {
            age+=Time.deltaTime;float t=Mathf.Clamp01(age/Mathf.Max(.01f,life));
            if(t>=1){Destroy(gameObject);return;}
            Color c=tint;c.a*=1-t;art.color=c;
            if(expand)transform.localScale=Vector3.one*Mathf.Lerp(size*.55f,size*1.4f,Mathf.Sqrt(t));
        }
    }
}
