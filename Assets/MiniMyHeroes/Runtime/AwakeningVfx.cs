using UnityEngine;
namespace MiniMyHeroes {
    // Pooled rising energy streaks and fragments: timed transformation, no gameplay effects.
    public sealed class AwakeningVfx : MonoBehaviour {
        Transform owner;
        SpriteRenderer[] rays;
        SpriteRenderer glow;
        Element element;
        public static AwakeningVfx Create(Transform parent,Transform owner,Element element) {
            var go=new GameObject("Malak awakening — rising energy");go.transform.SetParent(parent,false);
            var v=go.AddComponent<AwakeningVfx>();v.owner=owner;v.element=element;v.rays=new SpriteRenderer[22];
            Color c=ElementalVfx.Tint(element);
            v.glow=DungeonVisuals.Glow(go.transform,owner.position,new Color(c.r,c.g,c.b,.1f),4,-2);
            for(int i=0;i<v.rays.Length;i++){
                var child=new GameObject("Energy streak");child.transform.SetParent(go.transform,false);
                v.rays[i]=PrototypeArt.Visual(child,element==Element.Ice&&i%3==0?ElementalVfx.Shard:element==Element.Lightning&&i%3==0?ElementalVfx.ParticleArt(element,i):DungeonVisuals.Soft,Color.white,Vector2.one,140);
            }
            return v;
        }
        public void Animate(float elapsed){
            if(owner==null)return;
            float power=Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-.25f)/1.2f))*(1-Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-3.2f)/1.1f)));
            Color c=ElementalVfx.Tint(element);Quaternion rot=Camera.main!=null?Camera.main.transform.rotation:Quaternion.identity;
            glow.transform.position=owner.position;glow.color=new Color(c.r,c.g,c.b,power*.48f);
            for(int i=0;i<rays.Length;i++){
                float angle=i*2.39996f+elapsed*.9f;
                float phase=Mathf.Repeat(elapsed*(1.2f+i%4*.17f)+i*.113f,1);
                Vector3 pos=owner.position+new Vector3(Mathf.Cos(angle)*1.35f,Mathf.Sin(angle)*1.1f,-.22f)+rot*Vector3.up*(phase*3.3f);
                var r=rays[i];r.transform.position=pos;
                r.transform.rotation=rot*Quaternion.Euler(0,0,Mathf.Sin(angle)*17);
                r.transform.localScale=new Vector3(.12f+power*.14f,.25f+power*(.6f+phase*.7f),1);
                r.color=new Color(c.r*.7f+.3f,c.g*.7f+.3f,c.b*.7f+.3f,power*Mathf.Sin(phase*Mathf.PI)*.88f);
            }
        }
    }
}
