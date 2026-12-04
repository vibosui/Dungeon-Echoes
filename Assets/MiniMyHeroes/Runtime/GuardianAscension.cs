using UnityEngine;
namespace MiniMyHeroes {
    // Small reusable, animated silhouette layer. No per-frame instantiation or texture generation.
    public sealed class GuardianAscension : MonoBehaviour {
        SpriteRenderer[] motes;
        Transform body;
        Element form;
        float age;
        static Sprite Flame=>PrototypeArt.Make("v072_guardian_flame",64,96,(x,y)=>{
            float u=(x-31.5f)/31.5f,v=y/95f;
            float center=.24f*Mathf.Sin(v*7),width=.65f*Mathf.Pow(1-v,.7f);
            float d=Mathf.Abs(u-center);
            if(d>width||v<.04f)return Color.clear;
            return new Color(1,.3f+.65f*(1-d/Mathf.Max(.01f,width)),.09f+.3f*(1-v),Mathf.Clamp01((width-d)*5));
        });
        static Sprite Crystal=>PrototypeArt.Make("v072_guardian_shard",48,80,(x,y)=>{
            float u=(x-23.5f)/23.5f,v=(y-39.5f)/39.5f;
            float w=(1-Mathf.Abs(v))*.85f;
            if(Mathf.Abs(u)>w)return Color.clear;
            return u<-.12f?new Color(.16f,.47f,.76f,.8f):u<.15f?new Color(.90f,1,1):new Color(.43f,.82f,.98f,.9f);
        });
        static Sprite Arc=>PrototypeArt.Make("v072_guardian_arc",64,80,(x,y)=>{
            float v=y/79f,u=(x-31.5f)/31.5f;
            float z=.22f*Mathf.Sin(v*26)+.12f*Mathf.Sin(v*53);
            float d=Mathf.Abs(u-z);
            if(d>.18f)return Color.clear;
            return d<.045f?new Color(1,.94f,1):new Color(.54f,.22f,1,(.18f-d)*4);
        });
        public static GuardianAscension Create(Transform owner,Transform visual){
            var go=new GameObject("Elemental silhouette");go.transform.SetParent(owner,false);
            var fx=go.AddComponent<GuardianAscension>();fx.body=visual;fx.motes=new SpriteRenderer[10];
            var flame=Flame;var crystal=Crystal;var arc=Arc;
            for(int i=0;i<fx.motes.Length;i++){
                var child=new GameObject("Reusable elemental accent");child.transform.SetParent(go.transform,false);
                fx.motes[i]=PrototypeArt.Visual(child,flame,Color.white,Vector2.one,100);
                fx.motes[i].enabled=false;
            }
            return fx;
        }
        public void SetForm(Element e){
            if(form==e)return;form=e;
            Sprite sprite=e==Element.Fire?Flame:e==Element.Ice?Crystal:Arc;
            foreach(var m in motes){m.sprite=sprite;m.enabled=e!=Element.None;}
        }
        void LateUpdate(){
            if(form==Element.None||body==null)return;
            age+=Time.deltaTime;Quaternion r=Camera.main!=null?Camera.main.transform.rotation:Quaternion.identity;
            for(int i=0;i<motes.Length;i++){
                float sign=i%2==0?-1:1,k=(i/2)/4f,phase=Mathf.Repeat(age*(1.1f+i*.07f)+i*.17f,1);
                var m=motes[i];
                float x=sign*(.66f+.50f*k),y=.48f-k*.98f;
                if(form==Element.Fire){
                    m.transform.position=body.position+r*new Vector3(x+sign*.10f*Mathf.Sin(age*8+i),y+phase*.45f,.025f);
                    m.transform.localScale=new Vector3(.33f+.12f*Mathf.Sin(age*9+i),.78f+.28f*k,1);
                    m.transform.rotation=r*Quaternion.Euler(0,0,-sign*(12+16*k));
                    m.color=new Color(1,1,1,.54f+.42f*Mathf.Sin(phase*Mathf.PI));m.sortingOrder=90;
                }else if(form==Element.Ice){
                    m.transform.position=body.position+r*new Vector3(x,y+.06f*Mathf.Sin(age*2+i),.025f);
                    m.transform.localScale=new Vector3(.32f+.15f*k,.65f+.21f*k,1);
                    m.transform.rotation=r*Quaternion.Euler(0,0,-sign*(23+25*k));
                    m.color=new Color(1,1,1,.68f+.24f*Mathf.Sin(age*2+i));m.sortingOrder=91;
                }else{
                    m.transform.position=body.position+r*new Vector3(x+sign*.22f*Mathf.Sin(age*7+i),y+.10f*Mathf.Sin(age*11+i),.025f);
                    m.transform.localScale=new Vector3(.45f,.8f+.35f*k,1);
                    m.transform.rotation=r*Quaternion.Euler(0,0,sign*(25+Mathf.Sin(age*12+i)*28));
                    m.color=new Color(1,1,1,.12f+.83f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(age*13+i*2.7f)),2));m.sortingOrder=145;
                }
            }
        }
    }
}
