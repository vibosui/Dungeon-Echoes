using UnityEngine;
namespace MiniMyHeroes {
    // No hitboxes or damage: the familiar and its aura are presentation only.
    public sealed class ElementalCompanion : MonoBehaviour {
        DungeonSettings settings;
        Element element;
        ElementalCrystal crystal;
        SpriteRenderer glow;
        SpriteRenderer[] motes;
        float angle,age;
        public static ElementalCompanion Attach(Transform player,Element e,DungeonSettings s) {
            var root=new GameObject("Elemental companion — "+e);
            root.transform.SetParent(player,false);
            var c=root.AddComponent<ElementalCompanion>();c.settings=s;c.element=e;c.Build();return c;
        }
        void Build() {
            crystal=ElementalCrystal.Spawn(transform,element,Mathf.Clamp(settings.crystalSize,.35f,1.2f));
            glow=DungeonVisuals.Glow(transform,transform.position,ElementalVfx.Tint(element),2.8f,-3);
            int count=element==Element.Lightning?8:14;
            motes=new SpriteRenderer[count];
            for(int i=0;i<count;i++) {
                var g=new GameObject("Aura "+element+" "+i);g.transform.SetParent(transform,false);
                motes[i]=PrototypeArt.Visual(g,ElementalVfx.ParticleArt(element,i),Color.white,Vector2.one*.25f,108);
            }
        }
        void LateUpdate() {
            age+=Time.deltaTime;angle+=Time.deltaTime*Mathf.Clamp(settings.crystalOrbitSpeed,20,180);
            Camera cam=Camera.main;Quaternion rotation=cam!=null?cam.transform.rotation:Quaternion.identity;
            float a=angle*Mathf.Deg2Rad;
            float r=Mathf.Clamp(settings.crystalOrbitRadius,.65f,2f);
            Vector3 orbit=new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,-.80f-.12f*Mathf.Sin(age*4));
            crystal.SetPose(transform.position+orbit,rotation,age*105,Mathf.Sin(a)>0?85:115);
            Color tint=ElementalVfx.Tint(element);
            glow.enabled=settings.elementalAura;
            glow.color=new Color(tint.r,tint.g,tint.b,.24f+.055f*Mathf.Sin(age*3));
            glow.transform.localPosition=Vector3.forward*.008f;
            for(int i=0;i<motes.Length;i++) {
                var m=motes[i];m.enabled=settings.elementalAura;if(!m.enabled)continue;
                float seed=i*2.399963f;
                float phase=Mathf.Repeat(age*(element==Element.Fire?.68f:.39f)+i/(float)motes.Length,1);
                float theta=seed+age*(element==Element.Ice?-.9f:.6f);
                float radius=.64f+.27f*Mathf.Sin(seed*3+age*1.3f);
                Vector3 flat=new Vector3(Mathf.Cos(theta)*radius,Mathf.Sin(theta)*radius,0);
                float opacity=Mathf.Sin(phase*Mathf.PI);
                if(element==Element.Fire) {
                    m.transform.localPosition=flat+rotation*Vector3.up*(phase*1.15f);
                    m.transform.rotation=rotation*Quaternion.Euler(0,0,12*Mathf.Sin(age*5+seed));
                    m.transform.localScale=new Vector3(.15f+.10f*opacity,.24f+.27f*phase,1);
                    m.color=new Color(1,1,1,.8f*opacity);
                } else if(element==Element.Ice) {
                    m.transform.localPosition=flat+rotation*Vector3.up*(.20f+.30f*Mathf.Sin(seed+age*2));
                    m.transform.rotation=rotation*Quaternion.Euler(0,0,age*80+i*43);
                    float size=i%4==0?.45f:.23f;
                    m.transform.localScale=Vector3.one*size;
                    m.color=new Color(1,1,1,.36f+.48f*opacity);
                } else {
                    m.transform.localPosition=flat+rotation*Vector3.up*(.30f+.35f*Mathf.Sin(seed));
                    m.transform.rotation=rotation*Quaternion.Euler(0,0,seed*Mathf.Rad2Deg+Mathf.Floor(age*9)*47);
                    m.transform.localScale=new Vector3(.44f,.32f,1);
                    m.color=new Color(1,1,1,Mathf.Sin(age*13+seed*4)>.36f?.92f:0);
                }
                m.sortingOrder=Mathf.Sin(theta)>0?84:116;
            }
        }
    }
}
