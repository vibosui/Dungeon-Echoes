using UnityEngine;
namespace MiniMyHeroes {
    public sealed class AttackImpact : MonoBehaviour {
        SpriteRenderer[] sparks;
        Vector2[] directions;
        float elapsed;
        public static void Play(Transform parent,Vector2 p,Color tint) {
            var root=new GameObject("Hit sparks"); root.transform.SetParent(parent,false); root.transform.position=p;
            var fx=root.AddComponent<AttackImpact>(); fx.sparks=new SpriteRenderer[4]; fx.directions=new Vector2[4];
            float start=Random.Range(0f,90f);
            for(int i=0;i<4;i++) {
                float a=start+i*90+Random.Range(-15f,15f),r=a*Mathf.Deg2Rad;
                fx.directions[i]=new Vector2(Mathf.Cos(r),Mathf.Sin(r));
                var g=PrototypeArt.Shape("Spark",root.transform,p, new Vector2(.20f,.045f),PrototypeArt.Square,Color.Lerp(tint,Color.white,.6f),28);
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
