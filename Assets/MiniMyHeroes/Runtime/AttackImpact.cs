using UnityEngine;
namespace MiniMyHeroes {
    public sealed class AttackImpact : MonoBehaviour {
        SpriteRenderer[] sparks;
        Vector2[] directions;
        SpriteRenderer core;
        float elapsed,duration,reach;
        static Sprite Spark=>PrototypeArt.Make("v072_impact_spark",64,16,(x,y)=>{
            float t=x/63f,w=7*(1-t);float d=Mathf.Abs(y-7.5f);
            if(d>w)return Color.clear;
            return new Color(1,1,1,Mathf.Clamp01((w-d)*.8f));
        });
        static Sprite Star=>PrototypeArt.Make("v072_hit_star",64,64,(x,y)=>{
            float u=(x-31.5f)/31.5f,v=(y-31.5f)/31.5f;
            float a=Mathf.Abs(u),b=Mathf.Abs(v),d=a+b;
            float spike=Mathf.Min(a,b)+Mathf.Max(a,b)*.13f;
            return d<.33f||spike<.13f&&d<1?new Color(1,1,1,Mathf.Clamp01((1-d)*3)):Color.clear;
        });
        public static void Play(Transform parent,Vector2 p,Color tint,bool special=false,Element element=Element.None,Vector2 direction=default) {
            if(element!=Element.None)ElementalVfx.Impact(parent,p,element,special);
            var root=new GameObject("Directional hit feedback");root.transform.SetParent(parent,false);root.transform.position=p;
            var fx=root.AddComponent<AttackImpact>();int count=special?9:5;fx.sparks=new SpriteRenderer[count];fx.directions=new Vector2[count];
            fx.duration=special?.28f:.20f;fx.reach=special?1.0f:.58f;
            Color light=Color.Lerp(tint,Color.white,.7f);
            var cg=PrototypeArt.Shape("Impact core",root.transform,p,Vector2.one*(special?.85f:.48f),Star,light,137);
            fx.core=cg.GetComponent<SpriteRenderer>();cg.transform.localPosition=Vector3.back*.19f;
            float start=direction.sqrMagnitude>.001f?Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg:Random.Range(0f,360f);
            for(int i=0;i<count;i++){
                float a=start+Mathf.Lerp(-85,85,i/(float)(count-1))+Random.Range(-9f,9f),r=a*Mathf.Deg2Rad;
                fx.directions[i]=new Vector2(Mathf.Cos(r),Mathf.Sin(r));
                var go=PrototypeArt.Shape("Impact streak",root.transform,p,new Vector2(special?.53f:.34f,special?.085f:.065f),Spark,light,136);
                go.transform.rotation=Quaternion.Euler(0,0,a);fx.sparks[i]=go.GetComponent<SpriteRenderer>();
            }
            if(special)DungeonVisuals.Burst(parent,p,tint,1.15f,.31f,true);
        }
        void Update(){
            elapsed+=Time.deltaTime;float t=elapsed/duration;
            if(t>=1){Destroy(gameObject);return;}
            if(core!=null){Color c=core.color;c.a=Mathf.Clamp01(1-t*3);core.color=c;core.transform.localScale=Vector3.one*(.45f+.45f*Mathf.Min(1,t*4));}
            for(int i=0;i<sparks.Length;i++){
                var s=sparks[i];s.transform.localPosition=(Vector3)(directions[i]*Mathf.Lerp(.07f,reach,Mathf.Sqrt(t)))+Vector3.back*.17f;
                Color c=s.color;c.a=1-t*t;s.color=c;
            }
        }
    }
}
