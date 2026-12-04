using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    // The actual FBX authored by the student is loaded from Resources, including in a player build.
    public sealed class ElementalCrystal : MonoBehaviour {
        readonly List<Renderer> renderers=new List<Renderer>();
        readonly List<Material> owned=new List<Material>();
        Transform pivot;
        bool thinLightning;
        Element element;
        float originalHeight;
        public void SetHeight(float height){transform.localScale=Vector3.one*(height/Mathf.Max(.01f,originalHeight));}
        SpriteRenderer fallback;
        public static ElementalCrystal Spawn(Transform parent,Element element,float height) {
            var root=new GameObject("Crystal "+element);
            root.transform.SetParent(parent,false);
            var c=root.AddComponent<ElementalCrystal>();
            c.Build(element,height);
            return c;
        }
        void Build(Element element,float height) {
            this.element=element;originalHeight=height;
            var p=new GameObject("Rotating model pivot");
            p.transform.SetParent(transform,false);pivot=p.transform;
            var asset=Resources.Load<GameObject>("ElementalCrystals/Crystal_"+element);
            if(asset==null) { Missing(element,height);return; }
            var model=Instantiate(asset,pivot,false);
            model.transform.localPosition=Vector3.zero;
            // Compute the complete imported model bounds (all shards); normalize independently of export units.
            var rs=model.GetComponentsInChildren<Renderer>(true);
            if(rs.Length==0) { Destroy(model);Missing(element,height);return; }
            Bounds bounds=rs[0].bounds;
            foreach(var r in rs)bounds.Encapsulate(r.bounds);
            float extent=Mathf.Max(bounds.size.x,Mathf.Max(bounds.size.y,bounds.size.z));
            if(extent<.00001f) { Destroy(model);Missing(element,height);return; }
            model.transform.localPosition-=pivot.InverseTransformPoint(bounds.center);
            if(element==Element.Lightning) {
                // The lightning model may have a different authoring axis from the hexagonal crystals.
                // Orient its longest dimension vertically and its thinnest dimension towards the camera.
                Vector3 size=bounds.size;
                Vector3[] axes={Vector3.right,Vector3.up,Vector3.forward};
                int up=1;
                if(size.x>size[up]*1.04f)up=0;
                if(size.z>size[up]*1.04f)up=2;
                int depth=up==2?0:2;
                for(int i=0;i<3;i++)if(i!=up&&size[i]<size[depth])depth=i;
                var aligned=new GameObject("Upright lightning alignment");
                aligned.transform.SetParent(pivot,false);
                model.transform.SetParent(aligned.transform,false);
                aligned.transform.localRotation=Quaternion.Inverse(Quaternion.LookRotation(axes[depth],axes[up]));
                thinLightning=size[depth]<extent*.22f;
                if(size[depth]<extent*.025f)Debug.LogWarning("Dungeon Echoes: Lightning FBX is nearly planar. Check the Blender side view and closed faces if needed.");
            }
            pivot.localScale=Vector3.one*(height/extent);
            Shader shader=Resources.Load<Shader>("ElementalCrystals/CrystalFacet");
            if(shader==null)shader=Shader.Find("DungeonEchoes/CrystalFacet");
            foreach(var r in rs) {
                renderers.Add(r);
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows=false;
                if(shader==null)continue;
                var old=r.sharedMaterials;
                var mats=new Material[Mathf.Max(1,old.Length)];
                for(int i=0;i<mats.Length;i++) {
                    Color color=ElementalVfx.Tint(element);
                    if(i<old.Length&&old[i]!=null) {
                        var original=old[i];
                        Color imported=original.HasProperty("_BaseColor")?original.GetColor("_BaseColor"):original.HasProperty("_Color")?original.GetColor("_Color"):Color.white;
                        float chroma=Mathf.Max(imported.r,Mathf.Max(imported.g,imported.b))-Mathf.Min(imported.r,Mathf.Min(imported.g,imported.b));
                        if(chroma>.10f)color=Color.Lerp(ElementalVfx.Tint(element),imported,element==Element.Lightning?.42f:.72f);
                    }
                    var m=new Material(shader);
                    m.SetColor("_BaseColor",color);
                    m.SetColor("_Accent",ElementalVfx.Tint(element));
                    mats[i]=m;owned.Add(m);
                }
                r.sharedMaterials=mats;
            }
            if(shader==null)Debug.LogWarning("Dungeon Echoes: crystal facet shader unavailable; using imported materials.");
        }
        void Missing(Element e,float height) {
            Debug.LogError("Dungeon Echoes: missing or invalid FBX Resources/ElementalCrystals/Crystal_"+e+". Reimport or run git lfs pull. Temporary icon only.");
            fallback=PrototypeArt.Visual(pivot.gameObject,ElementalVfx.Shard,ElementalVfx.Tint(e),Vector2.one*height,110);
        }
        public void SetPose(Vector3 pos,Quaternion cameraRotation,float spin,int order) {
            transform.position=pos;
            if(fallback!=null){pivot.rotation=cameraRotation*Quaternion.Euler(0,0,spin*.12f);fallback.sortingOrder=order;return;}
            // Unity FBX up is Y; the camera-facing vertical axis keeps its silhouette legible.
            float yaw=thinLightning?Mathf.Sin(spin*Mathf.Deg2Rad)*26:spin;
            float roll=element==Element.Lightning?Mathf.Sin(spin*Mathf.Deg2Rad*.8f)*5:0;
            pivot.rotation=cameraRotation*Quaternion.Euler(-7,yaw,roll);
            foreach(var r in renderers)if(r!=null)r.sortingOrder=order;
        }
        void OnDestroy(){foreach(var m in owned)if(m!=null)Destroy(m);}
    }
}
