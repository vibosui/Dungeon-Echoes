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
        static Sprite Icon(OrbKind k) => PrototypeArt.Make("orb_icon_v04_"+k,32,32,(x,y)=> {
            float dx=(x-15.5f)*.75f,dy=(y-15.5f)*.75f; float r=Mathf.Sqrt(dx*dx+dy*dy);
            if(r>11)return Color.clear;
            if(r>9.3f)return new Color(.15f,.20f,.25f);
            if(r>8.5f)return Color.Lerp(Tint(k),Color.white,.45f);
            bool symbol=k==OrbKind.Health?(Mathf.Abs(dx)<=2&&Mathf.Abs(dy)<=6||Mathf.Abs(dy)<=2&&Mathf.Abs(dx)<=6):k==OrbKind.Speed?(dy>=-6&&dy<=6&&Mathf.Abs(Mathf.Abs(dx)-(6-Mathf.Abs(dy)))<=1&&dy>=0||Mathf.Abs(dx)<=1&&dy<1&&dy>=-6):(r>=5&&r<=6||dx>=0&&dx<=4&&Mathf.Abs(dy)<=1||Mathf.Abs(dx)<=1&&dy>=0&&dy<=4);
            return symbol?Color.white:Color.Lerp(Tint(k)*.45f,Tint(k),Mathf.Clamp01(.65f+dy*.05f));
        });
        public void Init(DungeonSettings s,OrbKind k) {
            settings=s; kind=k;
            var g=new GameObject("Floating icon"); g.transform.SetParent(transform,false); art=g.transform;
            PrototypeArt.Visual(g,Icon(k),Color.white,Vector2.one*.58f,110);
            DungeonVisuals.Shadow(transform,.58f);
            halo=DungeonVisuals.Glow(transform,Vector2.zero,Tint(k),.92f,109);
        }
        public bool Tick(float dt,DungeonPlayer player,DungeonGame game) {
            age+=dt; if(age>=settings.orbLifetime)return false;
            Vector2 target=player.transform.position,pos=transform.position;
            float distance=Vector2.Distance(target,pos);
            if(player.CanCollect(kind)) {
                if(distance<settings.orbMagnetRadius) { Vector2 next=Vector2.MoveTowards(pos,target,settings.orbMagnetSpeed*dt); if(game.InBounds(next,-.05f))pos=next; transform.position=pos; }
                if(Vector2.Distance(pos,target)<=.45f) { player.Collect(kind); return false; }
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
