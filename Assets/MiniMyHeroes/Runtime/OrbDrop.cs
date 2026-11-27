using UnityEngine;
namespace MiniMyHeroes {
    public enum OrbKind { Health, Speed, Haste }
    public sealed class OrbDrop : MonoBehaviour {
        DungeonSettings settings;
        OrbKind kind;
        Transform art;
        float age;
        public static Color Tint(OrbKind k) => k==OrbKind.Health?new Color(.34f,1,.48f):k==OrbKind.Speed?new Color(.30f,.85f,1):new Color(1,.75f,.28f);
        static Sprite Icon(OrbKind k) => PrototypeArt.Make("orb_icon_"+k,24,24,(x,y)=> {
            int dx=x-12,dy=y-12; float r=Mathf.Sqrt(dx*dx+dy*dy);
            if(r>11)return Color.clear;
            if(r>9)return new Color(.12f,.17f,.23f);
            bool symbol=k==OrbKind.Health?(Mathf.Abs(dx)<=2&&Mathf.Abs(dy)<=6||Mathf.Abs(dy)<=2&&Mathf.Abs(dx)<=6):k==OrbKind.Speed?(dy>=-6&&dy<=6&&Mathf.Abs(Mathf.Abs(dx)-(6-Mathf.Abs(dy)))<=1&&dy>=0||Mathf.Abs(dx)<=1&&dy<1&&dy>=-6):(r>=5&&r<=6||dx>=0&&dx<=4&&Mathf.Abs(dy)<=1||Mathf.Abs(dx)<=1&&dy>=0&&dy<=4);
            return symbol?Color.white:Tint(k)*(r<7?.72f:1);
        });
        public void Init(DungeonSettings s,OrbKind k) {
            settings=s; kind=k;
            var g=new GameObject("Floating icon"); g.transform.SetParent(transform,false); art=g.transform;
            PrototypeArt.Visual(g,Icon(k),Color.white,Vector2.one*.55f,13);
        }
        public bool Tick(float dt,DungeonPlayer player) {
            age+=dt; if(age>=settings.orbLifetime)return false;
            Vector2 target=player.transform.position,pos=transform.position;
            float distance=Vector2.Distance(target,pos);
            if(player.CanCollect(kind)) {
                if(distance<settings.orbMagnetRadius) { pos=Vector2.MoveTowards(pos,target,settings.orbMagnetSpeed*dt); transform.position=pos; }
                if(Vector2.Distance(pos,target)<=.45f) { player.Collect(kind); return false; }
            }
            art.localPosition=Vector3.up*(.10f+Mathf.Sin(age*5)*.08f);
            var r=art.GetComponent<SpriteRenderer>(); r.color=new Color(1,1,1,settings.orbLifetime-age<2? .35f+.65f*Mathf.Abs(Mathf.Sin(age*12)):1);
            return true;
        }
    }
}
