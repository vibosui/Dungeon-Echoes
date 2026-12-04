using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        public void Fire(Vector2 p,Vector2 dir,float speed,float damage,bool boss) {
            if(Current!=State.Combat)return;
            var g=new GameObject("Enemy projectile");
            g.transform.SetParent(actors,false);
            g.transform.position=p;
            var projectile=g.AddComponent<DungeonProjectile>();
            projectile.Init(this,dir,speed*ProjectileSpeedFactor,damage,boss);
            Sound(boss?"bossShot":"arrow");
            bullets.Add(projectile);
        }
        public float BasicCadence => settings.basicCooldown*(NextBasicStage==2?1.22f:.89f);
        public void Strike(DungeonPlayer player,bool combo) {
            Sound(combo?"heavy":player.Element==Element.None?"slash":player.Element.ToString());
            int stage;
            if(combo) { stage=specialStage; specialStage=(specialStage+1)%3; }
            else { stage=NextBasicStage; basicStage=(stage+1)%3; lastBasic=Time.time; }
            bool energy=player.Upgrade==AttackUpgrade.Energy;
            float baseRange=combo?settings.comboRange:settings.basicRange;
            float range=baseRange*(stage==0?.95f:stage==1?1f:1.22f);
            float angle=(combo?settings.comboAngle:settings.basicAngle)*(stage==0?.83f:stage==1?1.18f:.48f);
            if(player.Upgrade==AttackUpgrade.Wide)angle+=settings.wideBonusAngle;
            angle=Mathf.Clamp(angle,10,360);
            float multiplier=stage==0?.85f:stage==1?.95f:1.2f;
            float duration=Mathf.Max(.05f,settings.slashDuration*(stage==0?.85f:stage==1?1f:1.14f));
            if(combo)duration=Mathf.Min(duration,Mathf.Max(.05f,settings.comboInterval*.92f));
            Color color=player.Element==Element.None&&combo?new Color(1,.75f,.35f):ElementColor(player.Element);
            SlashEffect.Play(effects,player.transform,player.Aim,energy?range*.72f:range,angle,color,duration,stage==1,stage,combo,player.Element,player.Upgrade==AttackUpgrade.Wide);
            if(combo)DungeonVisuals.Burst(effects,player.transform.position,color,.65f+stage*.20f,.23f,stage==2);
            strikes.Add(new PendingStrike{dir=player.Aim,combo=combo,energy=energy,stage=stage,range=range,angle=angle,multiplier=multiplier,element=player.Element,remaining=duration*(stage==2?.51f:.44f)});
        }
        public void BeginSpecialCombo() { specialStage=0; }
        void TickStrikes(float dt) {
            for(int i=strikes.Count-1;i>=0;i--) {
                var hit=strikes[i]; hit.remaining-=dt;
                if(hit.remaining>0)continue;
                strikes.RemoveAt(i); ResolveStrike(hit); if(phase.Pending)break;
            }
        }
        void ResolveStrike(PendingStrike hit) {
            Vector2 origin=Player.transform.position;
            if(hit.energy) {
                energyShots.Add(EnergySlash.Launch(this,effects,origin,hit.dir,ElementColor(hit.element),hit.combo,hit.multiplier,hit.stage,hit.element));
                return;
            }
            if(Player.Upgrade==AttackUpgrade.Wide)BlockProjectiles(origin,hit.dir,hit.range,hit.angle);
            var hits=new List<DungeonEnemy>();
            foreach(var e in enemies) {
                if(e==null||!e.Targetable)continue;
                Vector2 delta=(Vector2)e.transform.position-origin;
                if(CombatRules.InArc(delta,hit.dir,hit.range+e.Radius,hit.angle))hits.Add(e);
            }
            foreach(var e in hits) {
                if(!e.Alive||phase.Pending)continue;
                float dmg=CombatRules.StrikeDamage(settings.basicDamage,settings.comboFlatDamage,settings.comboMaxHealthFraction,e.MaxHealth,hit.combo,hit.multiplier);
                ApplyDirectHit(e,origin,dmg,hit.combo,hits,hit.element);
            }
        }
        void BlockProjectiles(Vector2 origin,Vector2 direction,float range,float angle) {
            for(int i=bullets.Count-1;i>=0;i--) {
                var b=bullets[i];if(b==null){bullets.RemoveAt(i);continue;}
                Vector2 delta=(Vector2)b.transform.position-origin;
                float distance=delta.magnitude;
                float tolerance=Mathf.Asin(Mathf.Clamp01(b.Radius/Mathf.Max(.001f,distance)))*Mathf.Rad2Deg;
                if(distance>range+b.Radius||(distance>.02f&&Vector2.Angle(direction,delta)>angle*.5f+tolerance))continue;
                DungeonVisuals.Burst(effects,b.transform.position,new Color(.87f,.97f,1,.9f),.48f,.17f,true);
                Destroy(b.gameObject);bullets.RemoveAt(i); Sound("parry");
            }
        }
        public void EnergyHit(Vector2 from,Vector2 to,HashSet<DungeonEnemy> already,Element element,bool combo,float multiplier,float width) {
            var hits=new List<DungeonEnemy>();
            foreach(var e in enemies) {
                if(e==null||!e.Targetable||already.Contains(e))continue;
                Vector2 target=e.transform.position;
                if(CombatRules.SegmentDistance(from,to,target)<=width*.5f+e.Radius)hits.Add(e);
            }
            foreach(var e in hits)already.Add(e);
            foreach(var e in hits)if(e.Alive&&!phase.Pending) {
                float dmg=CombatRules.StrikeDamage(settings.basicDamage,settings.comboFlatDamage,settings.comboMaxHealthFraction,e.MaxHealth,combo,multiplier)*settings.energyDamageMultiplier*settings.energyBalanceFactor;
                ApplyDirectHit(e,from,dmg,combo,hits,element);
            }
        }
        void ApplyDirectHit(DungeonEnemy e,Vector2 origin,float dmg,bool combo,List<DungeonEnemy> direct,Element element) {
            Vector2 pos=e.transform.position;
            float applied=e.Hurt(dmg);
            if(applied<=0)return;
            e.Impact((pos-origin).normalized);
            PunchFeedback(combo);
            Player.Leech(applied); if(!combo)Player.GainImpact(applied); totalDamage+=applied; Sound(element==Element.None?"hit":element.ToString()+"Hit");
            if(applied>0)AttackImpact.Play(effects,pos,combo&&element==Element.None?new Color(1,.75f,.35f):ElementColor(element),combo,element,(pos-origin).normalized);
            if(element!=Element.None) {
                if(e.Alive)e.ApplyElement(element);
                if(element==Element.Lightning)Chain(e,direct,dmg);
            }
        }
        void Chain(DungeonEnemy source,List<DungeonEnemy> direct,float dmg) {
            DungeonEnemy best=null;
            float distance=settings.lightningRadius;
            foreach(var e in enemies) {
                if(e==null||!e.Targetable||direct.Contains(e))continue;
                float d=Vector2.Distance(e.transform.position,source.transform.position);
                if(d<distance) {
                    distance=d;
                    best=e;
                }
            }if(best!=null) {
                Vector2 from=source.transform.position,to=best.transform.position;
                float chained=best.Hurt(dmg*settings.lightningFraction); Player.Leech(chained); totalDamage+=chained;
                ElementalVfx.Bolt(effects,from,to,.20f,true);
                ElementalVfx.Impact(effects,to,Element.Lightning,false);
            }
        }
        static Color ElementColor(Element e) {
            switch(e) {
                case Element.Fire:return new Color(1,.43f,.19f);
                case Element.Ice:return new Color(.38f,.85f,1);
                case Element.Lightning:return new Color(.85f,.62f,1);
                default:return new Color(.88f,.93f,1);
            }
        }
        public void Pulse(Vector2 p,Color c,float size) {
            DungeonVisuals.Burst(effects,p,c,size,.25f,false);
        }

    }
}
