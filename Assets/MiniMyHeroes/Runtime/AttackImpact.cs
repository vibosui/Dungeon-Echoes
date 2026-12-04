using UnityEngine;
namespace MiniMyHeroes {
    public sealed class AttackImpact : MonoBehaviour {
        SpriteRenderer[] sparks;
        Vector2[] directions;
        float elapsed;
        public static void Play(Transform parent,Vector2 p,Color tint,bool special=false,Element element=Element.None) {
            if(element!=Element.None) { ElementalVfx.Impact(parent,p,element,special); return; }
            DungeonVisuals.Burst(parent,p,new Color(1,.89f,.66f,.7f),special?1.35f:.70f,.11f,true);
            var root=new GameObject("Hit sparks"); root.transform.SetParent(parent,false); root.transform.position=p;
            var fx=root.AddComponent<AttackImpact>(); int count=special?13:8; fx.sparks=new SpriteRenderer[count]; fx.directions=new Vector2[count];
            DungeonVisuals.Burst(parent,p,tint,special?1.15f:.75f,special?.25f:.17f,element!=Element.None);
            float start=Random.Range(0f,90f);
            for(int i=0;i<count;i++) {
                float a=start+i*360f/count+Random.Range(-15f,15f),r=a*Mathf.Deg2Rad;
                fx.directions[i]=new Vector2(Mathf.Cos(r),Mathf.Sin(r));
                var g=PrototypeArt.Shape("Spark",root.transform,p, new Vector2(special?.32f:.23f,.055f),HudArt.Icon(0),Color.Lerp(tint,Color.white,.6f),128);
                g.transform.rotation=Quaternion.Euler(0,0,a); fx.sparks[i]=g.GetComponent<SpriteRenderer>();
            }
        }
        void Update() {
            elapsed+=Time.deltaTime; float t=elapsed/.13f;
            if(t>=1){Destroy(gameObject);return;}
            for(int i=0;i<sparks.Length;i++) {
                var s=sparks[i]; s.transform.localPosition=directions[i]*Mathf.Lerp(.10f,.45f,Mathf.Sqrt(t));
                Color c=s.color;c.a=1-t;s.color=c;
            }
        }
    }
}
