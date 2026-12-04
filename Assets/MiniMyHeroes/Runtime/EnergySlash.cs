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
        Vector2 visualSize;
        Transform visual;
        Sprite waveArt;
        public static EnergySlash Launch(DungeonGame game,Transform parent,Vector2 origin,Vector2 dir,Color tint,bool combo,float multiplier,int stage,Element element) {
            float width=game.settings.energyWidth*(stage==0?.85f:stage==1?1.4f:.7f)*(combo?1.18f:1f);
            Vector2 size=new Vector2(width*(stage==2?1.6f:1f),width);
            var g=new GameObject("Energy blade — logical center");
            g.transform.SetParent(parent,false);g.transform.position=origin;
            var artwork=PrototypeArt.Shape("Centered energy artwork",g.transform,origin,size,UpgradeArt.Wave(element,stage),Color.white,124);
            artwork.transform.localPosition=Vector3.back*ElementalVfx.FlightElevation;
            artwork.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
            var s=g.AddComponent<EnergySlash>(); s.game=game; s.direction=dir.normalized; s.remaining=Mathf.Max(.1f,game.settings.energyRange*(stage==2?1.25f:1f)); s.element=element; s.combo=combo; s.multiplier=multiplier; s.width=width; s.tint=tint;s.visualSize=size;s.visual=artwork.transform;s.waveArt=UpgradeArt.Wave(element,stage);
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
                ElementalVfx.FlightGhost(transform.parent,from,direction,element,visualSize,waveArt);
            }
            if(wall) {
                if(element==Element.None)DungeonVisuals.Burst(transform.parent,to,tint,.60f,.18f,false);
                else ElementalVfx.Impact(transform.parent,to,element,false);
            }
            return remaining>.001f&&!wall;
        }
    }
}
