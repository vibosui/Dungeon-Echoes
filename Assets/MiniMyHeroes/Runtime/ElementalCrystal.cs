using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    // The actual FBX authored by the student is loaded from Resources, including in a player build.
    public sealed class ElementalCrystal : MonoBehaviour {
        readonly List<Renderer> renderers=new List<Renderer>();
        readonly List<Material> owned=new List<Material>();
        Transform pivot;
        SpriteRenderer fallback;
        public static ElementalCrystal Spawn(Transform parent,Element element,float height) {
            var root=new GameObject("Crystal "+element);
            root.transform.SetParent(parent,false);
            var c=root.AddComponent<ElementalCrystal>();
            c.Build(element,height);
            return c;
        }
        void Build(Element element,float height) {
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
                        if(chroma>.10f)color=imported;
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
            pivot.rotation=cameraRotation*Quaternion.Euler(-12,0,0)*Quaternion.Euler(0,spin,0);
            foreach(var r in renderers)if(r!=null)r.sortingOrder=order;
        }
        void OnDestroy(){foreach(var m in owned)if(m!=null)Destroy(m);}
    }
}
