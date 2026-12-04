using UnityEngine;
namespace MiniMyHeroes {
    // No hitboxes or damage: the familiar and its aura are presentation only.
    public sealed class ElementalCompanion : MonoBehaviour {
        DungeonSettings settings;
        Element element;
        ElementalCrystal crystal;
        SpriteRenderer glow;
        SpriteRenderer[] motes;
        float angle,age,arcClock;
        bool transferring;
        public ElementalCrystal Crystal=>crystal;
        public void BeginTransfer(Transform parent,float height){
            transferring=true;transform.SetParent(parent,true);crystal.SetHeight(height);glow.enabled=false;
            foreach(var m in motes)m.enabled=false;
        }
        public void FinishTransfer(Transform owner){
            transform.SetParent(owner,false);transform.localPosition=Vector3.zero;transform.localRotation=Quaternion.identity;transform.localScale=Vector3.one;
            crystal.SetHeight(Mathf.Clamp(settings.crystalSize,.35f,1.2f));transferring=false;arcClock=0;
        }
        public static ElementalCompanion Attach(Transform player,Element e,DungeonSettings s,ElementalCrystal prepared=null) {
            var root=new GameObject("Elemental companion — "+e);
            root.transform.SetParent(player,false);
            var c=root.AddComponent<ElementalCompanion>();c.settings=s;c.element=e;c.Build(prepared);return c;
        }
        void Build(ElementalCrystal prepared) {
            float height=Mathf.Clamp(settings.crystalSize,.35f,1.2f);
            if(prepared!=null){
                crystal=prepared;crystal.transform.SetParent(transform,false);
                crystal.transform.localPosition=Vector3.zero;crystal.transform.localRotation=Quaternion.identity;
                crystal.SetHeight(height);crystal.gameObject.SetActive(true);
            }else crystal=ElementalCrystal.Spawn(transform,element,height);
            glow=DungeonVisuals.Glow(transform,transform.position,ElementalVfx.Tint(element),2.8f,-3);
            int count=element==Element.Lightning?0:element==Element.Fire?15:12;
            motes=new SpriteRenderer[count];
            for(int i=0;i<count;i++) {
                var g=new GameObject("Aura "+element+" "+i);g.transform.SetParent(transform,false);
                motes[i]=PrototypeArt.Visual(g,ElementalVfx.ParticleArt(element,i),Color.white,Vector2.one*.25f,108);
            }
        }
        void LateUpdate() {
            if(transferring||crystal==null)return;
            age+=Time.deltaTime;angle+=Time.deltaTime*Mathf.Clamp(settings.crystalOrbitSpeed,20,180);
            Camera cam=Camera.main;Quaternion rotation=cam!=null?cam.transform.rotation:Quaternion.identity;
            float a=angle*Mathf.Deg2Rad;
            float r=Mathf.Clamp(settings.crystalOrbitRadius,.65f,2f);
            Vector3 orbit=new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,-.80f-.12f*Mathf.Sin(age*4));
            crystal.SetPose(transform.position+orbit,rotation,age*105,Mathf.Sin(a)>0?85:115);
            Color tint=ElementalVfx.Tint(element);
            glow.enabled=settings.elementalAura;
            glow.color=new Color(tint.r,tint.g,tint.b,(element==Element.Lightning?.11f:.17f)+.035f*Mathf.Sin(age*3));
            glow.transform.localPosition=Vector3.forward*.008f;
            if(element==Element.Lightning&&settings.elementalAura) {
                arcClock-=Time.deltaTime;
                if(arcClock<=0) {
                    arcClock=.075f;
                    float theta=age*2.7f+Mathf.Sin(age*7.1f)*2;
                    Vector2 center=transform.position;
                    Vector2 a1=center+new Vector2(Mathf.Cos(theta),Mathf.Sin(theta))*.55f;
                    Vector2 a2=center+new Vector2(Mathf.Cos(theta+.8f),Mathf.Sin(theta+.8f))*(.85f+.22f*Mathf.Sin(age*11));
                    ElementalVfx.Bolt(transform,a1,a2,.095f,true);
                }
            }
            for(int i=0;i<motes.Length;i++) {
                var m=motes[i];m.enabled=settings.elementalAura;if(!m.enabled)continue;
                float seed=i*2.399963f;
                float phase=Mathf.Repeat(age*(element==Element.Fire?.68f:.39f)+i/(float)motes.Length,1);
                float theta=seed+age*(element==Element.Ice?-.9f:.6f);
                float radius=.64f+.27f*Mathf.Sin(seed*3+age*1.3f);
                Vector3 flat=new Vector3(Mathf.Cos(theta)*radius,Mathf.Sin(theta)*radius,0);
                float opacity=Mathf.Sin(phase*Mathf.PI);
                if(element==Element.Fire) {
                    m.transform.localPosition=flat+rotation*Vector3.up*(phase*.87f);
                    m.transform.rotation=rotation*Quaternion.Euler(0,0,18*Mathf.Sin(age*5+seed));
                    float size=i%5==0?.24f:.09f+.07f*opacity;
                    m.transform.localScale=Vector3.one*size;
                    m.color=new Color(1,1,1,.88f*opacity);
                } else if(element==Element.Ice) {
                    m.transform.localPosition=flat+rotation*Vector3.up*(.20f+.30f*Mathf.Sin(seed+age*2));
                    m.transform.rotation=rotation*Quaternion.Euler(0,0,age*80+i*43);
                    float size=i%4==0?.65f:i%4==1?.25f:.17f;
                    m.transform.localScale=Vector3.one*size;
                    m.color=i%4==0?new Color(.58f,.86f,1,.12f+.10f*opacity):new Color(1,1,1,.32f+.50f*opacity);
                } else {
                    // A few coherent tangential arcs circling the feet, not isolated long wires.
                    float arc=i*Mathf.PI*.5f+age*1.05f;
                    m.transform.localPosition=new Vector3(Mathf.Cos(arc)*.78f,Mathf.Sin(arc)*.78f,-.13f);
                    m.transform.rotation=Quaternion.Euler(0,0,arc*Mathf.Rad2Deg+90);
                    m.transform.localScale=new Vector3(.54f,.31f,1);
                    m.color=new Color(1,1,1,.20f+.75f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(age*10+i*2.1f)),2));
                    m.sortingOrder=42;continue;
                }
                m.sortingOrder=Mathf.Sin(theta)>0?84:116;
            }
        }
    }
}
