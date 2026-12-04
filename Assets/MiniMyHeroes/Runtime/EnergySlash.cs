using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    public enum AttackUpgrade { None, Wide, Energy }
    public sealed class EnergySlash : MonoBehaviour {
        DungeonGame game;
        Vector2 direction;
        float remaining,width,multiplier;
        bool combo;
        Element element;
        float trailClock;
        Color tint;
        readonly HashSet<DungeonEnemy> hit=new HashSet<DungeonEnemy>();
        // Thin crescent pointing right. Its full height corresponds to energyWidth.
        static Sprite Crescent => PrototypeArt.Make("energy_crescent_v021",64,64,(x,y)=> {
            float v=(y-31.5f)/30f;
            if(Mathf.Abs(v)>=1)return Color.clear;
            float edge=51-27*v*v, width=11*Mathf.Max(0,1-v*v);
            float d=edge-x;
            if(d<0||d>width)return Color.clear;
            return new Color(1,1,1,d<2?1:Mathf.Lerp(.15f,.85f,1-d/Mathf.Max(.01f,width)));
        });
        Sprite FlightArt=>element==Element.None?Crescent:ElementalVfx.EnergyArt(element);
        public static EnergySlash Launch(DungeonGame game,Transform parent,Vector2 origin,Vector2 dir,Color tint,bool combo,float multiplier,int stage,Element element) {
            float width=game.settings.energyWidth*(stage==0?.85f:stage==1?1.4f:.7f)*(combo?1.18f:1f);
            var g=PrototypeArt.Shape("Energy blade",parent,origin,new Vector2(width*(stage==2?1.6f:1f),width),element==Element.None?Crescent:ElementalVfx.EnergyArt(element),element==Element.None?Color.Lerp(tint,Color.white,.22f):Color.white,124);
            g.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
            var s=g.AddComponent<EnergySlash>(); s.game=game; s.direction=dir.normalized; s.remaining=Mathf.Max(.1f,game.settings.energyRange*(stage==2?1.25f:1f)); s.element=element; s.combo=combo; s.multiplier=multiplier; s.width=width; s.tint=tint;
            return s;
        }
        public bool Tick(float dt) {
            float step=Mathf.Min(remaining,Mathf.Max(.1f,game.settings.energySpeed)*dt);
            Vector2 from=transform.position,to=from+direction*step;
            if(!game.InBounds(from,0))return false;
            bool wall=game.ClipShot(from,ref to,.08f);
            game.EnergyHit(from,to,hit,element,combo,multiplier,width); transform.position=to; remaining-=step;
            trailClock+=dt;
            if(trailClock>.045f) {
                trailClock=0;
                if(element==Element.None)DungeonVisuals.Afterimage(transform.parent,from,direction,width,tint,FlightArt);
                else ElementalVfx.Trail(transform.parent,from,direction,element,width*.55f,combo);
            }
            if(wall) {
                if(element==Element.None)DungeonVisuals.Burst(transform.parent,to,tint,.60f,.18f,false);
                else ElementalVfx.Impact(transform.parent,to,element,false);
            }
            return remaining>.001f&&!wall;
        }
    }
}
