using UnityEngine;
namespace MiniMyHeroes {
    public enum OrbKind { Health, Speed, Haste }
    public sealed class OrbDrop : MonoBehaviour {
        DungeonSettings settings;
        OrbKind kind;
        Transform art;
        SpriteRenderer halo;
        float age;
        public static Color Tint(OrbKind k) => k==OrbKind.Health?new Color(.34f,1,.48f):k==OrbKind.Speed?new Color(.30f,.85f,1):new Color(1,.75f,.28f);
        static Sprite Icon(OrbKind k) => PrototypeArt.Make("v07_orb_"+k,96,96,(x,y)=>{
            Vector2 p=new Vector2((x-47.5f)/47.5f,(y-47.5f)/47.5f);
            float r=p.magnitude;
            if(r>.84f)return Color.clear;
            Color c=Tint(k);
            float lit=Mathf.Clamp01(.76f-.35f*p.x+.35f*p.y);
            Color col=Color.Lerp(c*.22f,c,lit);
            if(r>.72f)col=Color.Lerp(c,Color.white,.34f);
            if(r>.80f)col=c*.45f;
            bool symbol=k==OrbKind.Health?Mathf.Abs(p.x)<.13f&&Mathf.Abs(p.y)<.47f||Mathf.Abs(p.y)<.13f&&Mathf.Abs(p.x)<.47f:Mathf.Abs(p.x)<.10f&&p.y<.23f&&p.y>-.52f||p.y>.02f&&Mathf.Abs(Mathf.Abs(p.x)-(.51f-p.y))<.105f;
            if(symbol)col=Color.Lerp(c,Color.white,.85f);
            if(Vector2.Distance(p,new Vector2(-.39f,.42f))<.11f)col=Color.white;
            col.a=1;return col;
        });
        public void Init(DungeonSettings s,OrbKind k) {
            settings=s; kind=k;
            var g=new GameObject("Floating icon"); g.transform.SetParent(transform,false); art=g.transform;
            PrototypeArt.Visual(g,Icon(k),Color.white,Vector2.one*.67f,110);
            DungeonVisuals.Shadow(transform,.58f);
            halo=DungeonVisuals.Glow(transform,Vector2.zero,Tint(k),.92f,109);
        }
        public bool Tick(float dt,DungeonPlayer player,DungeonGame game) {
            age+=dt; if(age>=settings.orbLifetime)return false;
            Vector2 target=player.transform.position,pos=transform.position;
            float distance=Vector2.Distance(target,pos);
            if(player.CanCollect(kind)) {
                if(distance<settings.orbMagnetRadius) { Vector2 next=Vector2.MoveTowards(pos,target,settings.orbMagnetSpeed*Mathf.Lerp(.35f,1,1-distance/Mathf.Max(.01f,settings.orbMagnetRadius))*dt); if(game.InBounds(next,-.05f))pos=next; transform.position=pos; }
                if(Vector2.Distance(pos,target)<=.45f) { player.Collect(kind); DungeonVisuals.Burst(transform.parent,pos,Tint(kind),1.1f,.27f,true); return false; }
            }
            Quaternion rotation=Camera.main!=null?Camera.main.transform.rotation:Quaternion.identity;
            art.rotation=rotation;
            art.localPosition=rotation*Vector3.up*(.28f+Mathf.Sin(age*5)*.08f);
            halo.color=new Color(Tint(kind).r,Tint(kind).g,Tint(kind).b,.23f+.08f*Mathf.Sin(age*4));
            var r=art.GetComponent<SpriteRenderer>(); r.color=new Color(1,1,1,settings.orbLifetime-age<2? .35f+.65f*Mathf.Abs(Mathf.Sin(age*12)):1);
            return true;
        }
    }
}
