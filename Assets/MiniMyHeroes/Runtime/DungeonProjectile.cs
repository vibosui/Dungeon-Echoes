using UnityEngine;
namespace MiniMyHeroes {
    public sealed class DungeonProjectile : MonoBehaviour {
        DungeonGame game;
        Vector2 velocity;
        float damage,life=7,radius;
        public void Init(DungeonGame g,Vector2 direction,float speed,float dmg,bool boss) {
            game=g;
            velocity=direction.normalized*speed;
            damage=dmg;
            radius=boss ? .17f:.12f;
            PrototypeArt.Visual(gameObject,PrototypeArt.Orb,boss?new Color(1,.37f,.52f):new Color(1,.77f,.31f),Vector2.one*radius*2,15);
        }
        public bool Tick(float dt) {
            Vector2 old=transform.position, pos=old+velocity*dt;
            transform.position=pos;
            life-=dt;
            Vector2 target=game.Player.transform.position;
            Vector2 segment=pos-old;
            float t=segment.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(target-old,segment)/segment.sqrMagnitude):0;
            if(Vector2.Distance(old+segment*t,target)<radius+.28f) {
                game.Player.Hurt(damage);
                return false;
            }
            return life>0 && game.InBounds(pos,1);
        }
    }
}
