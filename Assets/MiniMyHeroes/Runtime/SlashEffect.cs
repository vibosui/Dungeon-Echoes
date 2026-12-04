using UnityEngine;
namespace MiniMyHeroes {
    // A single continuous tapered ribbon behind the physical sword; no filled cone.
    public sealed class SlashEffect : MonoBehaviour {
        const int Segments=28;
        Transform owner,blade;
        SpriteRenderer swordRenderer;
        Mesh mesh;
        Material material;
        MeshRenderer ribbon;
        readonly Vector3[] vertices=new Vector3[(Segments+1)*3];
        readonly Color[] colors=new Color[(Segments+1)*3];
        float elapsed,duration,range,angle,aim,sign;
        int stage;
        bool special,wide;
        Element element;
        float nextElementTrail;
        Color tint;
        static Sprite Sword => PrototypeArt.Make("slash_sword_v021",64,64,(x,y)=> {
            float dy=Mathf.Abs(y-31.5f);
            if(x>=14&&x<=19&&dy<7)return new Color(.91f,.72f,.31f);
            if(x>=6&&x<14&&dy<2.5f)return new Color(.54f,.37f,.24f);
            if(x>=20&&x<60&&dy<Mathf.Min(3.6f,(60-x)*.55f))return y>=32?Color.white:new Color(.53f,.76f,.9f);
            return Color.clear;
        });
        public static void Play(Transform parent,Transform owner,Vector2 dir,float range,float angle,Color color,float duration,bool reverse,int stage=0,bool special=false,Element element=Element.None,bool wide=false) {
            var root=new GameObject("Sword motion "+stage);
            root.transform.SetParent(parent,false); root.transform.position=owner.position;
            var fx=root.AddComponent<SlashEffect>();
            fx.owner=owner; fx.range=range; fx.angle=angle; fx.aim=Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg;
            fx.stage=stage; fx.special=special; fx.wide=wide; fx.element=element; fx.tint=color; fx.duration=Mathf.Max(.05f,duration); fx.sign=reverse?-1:1;
            var sword=new GameObject("Sword blade"); sword.transform.SetParent(root.transform,false);
            fx.swordRenderer=PrototypeArt.Visual(sword,Sword,Color.white,Vector2.one*range*1.22f,126); fx.blade=sword.transform;
            fx.BuildRibbon(); fx.Render();
        }
        void BuildRibbon() {
            var g=new GameObject("Continuous curved trail"); g.transform.SetParent(transform,false);
            mesh=new Mesh {name="Transient sword ribbon"}; mesh.MarkDynamic();
            var triangles=new int[Segments*12]; var uv=new Vector2[vertices.Length];
            int k=0;
            for(int i=0;i<Segments;i++)for(int j=0;j<2;j++) {
                int a=i*3+j,b=a+3;
                triangles[k++]=a; triangles[k++]=b; triangles[k++]=a+1;
                triangles[k++]=a+1; triangles[k++]=b; triangles[k++]=b+1;
            }
            for(int i=0;i<uv.Length;i++)uv[i]=new Vector2(.5f,.5f);
            mesh.vertices=vertices; mesh.uv=uv; mesh.triangles=triangles;
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            ribbon=g.AddComponent<MeshRenderer>(); ribbon.sortingOrder=124;
            var shader=Shader.Find("Sprites/Default");
            material=shader!=null?new Material(shader):new Material(swordRenderer.sharedMaterial);
            material.mainTexture=Texture2D.whiteTexture;
            if(material.HasProperty("_Color"))material.SetColor("_Color",Color.white);
            ribbon.sharedMaterial=material;
        }
        // Pull back, accelerate across the target, then ease out into follow-through.
        float Sweep(float t) {
            if(t<.13f)return Mathf.Lerp(0,-.09f,Mathf.SmoothStep(0,1,t/.13f));
            if(t<.75f) {
                float u=(t-.13f)/.62f;
                return Mathf.Lerp(-.09f,1,Mathf.SmoothStep(0,1,u));
            }
            return 1+.065f*Mathf.SmoothStep(0,1,(t-.75f)/.25f);
        }
        float Degrees(float progress)=>stage==2?aim+Mathf.Sin(progress*Mathf.PI)*angle*.10f:aim+sign*Mathf.LerpUnclamped(-angle*.5f,angle*.5f,progress);
        static Vector2 Polar(float degrees,float r) { float a=degrees*Mathf.Deg2Rad; return new Vector2(Mathf.Cos(a),Mathf.Sin(a))*r; }
        float Radius(float progress)=>stage==2?range*Mathf.Lerp(.53f,1.0f,Mathf.Clamp01(progress)):range*(.92f+.08f*Mathf.Sin(Mathf.Clamp01(progress)*Mathf.PI));
        void Update() { elapsed+=Time.deltaTime; if(elapsed>=duration||owner==null) { Destroy(gameObject); return; } Render(); }
        void Render() {
            if(owner==null)return;
            transform.position=owner.position+Vector3.back*.20f;
            float t=Mathf.Clamp01(elapsed/duration), progress=Sweep(t);
            float fade=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.72f,1,t));
            if(stage==2&&t>.75f)progress=Mathf.Lerp(1,.52f,Mathf.SmoothStep(0,1,(t-.75f)/.25f));
            float a=Degrees(progress);
            blade.localRotation=Quaternion.Euler(0,0,a);
            // Sprite's point is at ~.44 of its width; align point with the ribbon.
            blade.localPosition=Polar(a,Radius(progress)-range*1.22f*.4375f);
            swordRenderer.color=new Color(1,1,1,fade);
            if(element!=Element.None&&t>.15f&&t<.87f&&elapsed>=nextElementTrail) {
                nextElementTrail=elapsed+(element==Element.Lightning?.025f:.024f);
                Vector2 tip=(Vector2)transform.position+Polar(a,Radius(progress));
                Vector2 tangent=stage==2?Polar(aim,1):Polar(a+sign*90,1);
                ElementalVfx.Trail(transform.parent,tip,tangent,element,special?.83f:.57f,special);
            }
            float head=Mathf.Clamp01(progress), tail=Mathf.Max(0,head-Mathf.Min(wide?.80f:.62f,(wide?125f:76f)/Mathf.Max(1,angle)));
            tail=Mathf.Lerp(tail,head,Mathf.InverseLerp(.78f,1,t));
            ribbon.enabled=t>.13f&&head-tail>.003f;
            if(!ribbon.enabled)return;
            for(int i=0;i<=Segments;i++) {
                float u=(float)i/Segments,p=Mathf.Lerp(tail,head,u),d=Degrees(p),r=Radius(p);
                float width=range*(special?.17f:((element==Element.Fire||element==Element.Ice)?.15f:.105f))*Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*u)),.7f);
                if(wide)width*=1.40f;
                if(element==Element.Fire) {
                    float tooth=1-Mathf.Abs(Mathf.Repeat(u*9+elapsed*4,1)*2-1);
                    width*=.85f+1.25f*tooth;
                    r+=range*.065f*tooth*Mathf.Sin(Mathf.PI*u);
                }
                else if(element==Element.Ice) {
                    float facet=1-Mathf.Abs(Mathf.Repeat(u*9,1)*2-1);
                    width*=.85f+1.15f*facet;
                    r+=range*.065f*facet*Mathf.Sin(Mathf.PI*u);
                }
                else if(element==Element.Lightning)r+=range*.035f*Mathf.Sin(i*2.7f+Mathf.Floor(elapsed*42));
                float alpha=fade*Mathf.Pow(u,.65f)*Mathf.SmoothStep(0,1,(1-u)*10);
                int n=i*3;
                if(stage==2) {
                    Vector2 along=Polar(aim,r), across=Polar(aim+90,width*.75f);
                    vertices[n]=along-across; vertices[n+1]=along; vertices[n+2]=along+across;
                } else { vertices[n]=Polar(d,r-width); vertices[n+1]=Polar(d,r-width*.19f); vertices[n+2]=Polar(d,r); }
                colors[n]=new Color(tint.r,tint.g,tint.b,0);
                Color middle=Color.Lerp(tint,Color.white,.13f); middle.a=alpha*(wide?.94f:.78f); colors[n+1]=middle;
                Color edge=element==Element.Fire?new Color(1,.91f,.55f):Color.Lerp(tint,Color.white,.72f); edge.a=alpha; colors[n+2]=edge;
            }
            mesh.vertices=vertices; mesh.colors=colors; mesh.RecalculateBounds();
        }
        void OnDestroy() { if(mesh!=null)Destroy(mesh); if(material!=null)Destroy(material); }
    }
}
