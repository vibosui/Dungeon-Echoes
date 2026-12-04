using UnityEngine;
namespace MiniMyHeroes {
    public sealed class DungeonProjectile : MonoBehaviour {
        DungeonGame game;
        Vector2 velocity;
        float damage,life=7,radius;
        public float Radius=>radius;
        bool fromBoss;
        Element imbued;
        float trailClock;
        public void Init(DungeonGame g,Vector2 direction,float speed,float dmg,bool boss) {
            game=g; fromBoss=boss; imbued=boss?g.StolenElement:Element.None;
            velocity=direction.normalized*speed;
            damage=dmg;
            radius=boss ? .17f:.12f;
            Color tint=boss?new Color(1,.29f,.48f):new Color(1,.77f,.31f);
            if(boss)DungeonVisuals.Bullet(transform,velocity.normalized,radius,imbued==Element.None?tint:ElementalVfx.Tint(imbued));
            else {
                var arrow=new GameObject("Fletched arrow");
                arrow.transform.SetParent(transform,false);
                PrototypeArt.Visual(arrow,EnemyArt.Arrow,Color.white,Vector2.one*.66f,114);
                arrow.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);
                arrow.transform.localPosition=Vector3.back*.12f;
            }
        }
        public bool Tick(float dt) {
            Vector2 old=transform.position, pos=old+velocity*dt;
            bool wall=game.ClipShot(old,ref pos,radius);
            transform.position=pos;
            life-=dt;
            if(imbued!=Element.None){trailClock-=dt;if(trailClock<=0){trailClock=.16f;ElementalVfx.Trail(transform.parent,old,velocity.normalized,imbued,.28f,false);}}
            Vector2 target=game.Player.transform.position;
            Vector2 segment=pos-old;
            float t=segment.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(target-old,segment)/segment.sqrMagnitude):0;
            if(Vector2.Distance(old+segment*t,target)<radius+.28f) {
                if(fromBoss)game.BossHit(damage,imbued);else game.Player.Hurt(damage);
                return false;
            }
            if(wall)DungeonVisuals.Burst(transform.parent,pos,new Color(1,.65f,.45f,.65f),.32f,.13f,false);
            return life>0&&!wall;
        }
    }
}
