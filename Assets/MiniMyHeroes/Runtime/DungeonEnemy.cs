using UnityEngine;
namespace MiniMyHeroes {
    public enum EnemyKind {
        Melee, Shooter, Boss
    }
    public sealed partial class DungeonEnemy : MonoBehaviour {
        DungeonGame game;
        DungeonSettings s;
        SpriteRenderer visual;
        public EnemyKind Kind {
            get;
            private set;
        }
        public float Health {
            get;
            private set;
        } public float MaxHealth {
            get;
            private set;
        }
        public float Radius => Kind==EnemyKind.Boss ? .85f : .36f;
        public bool Alive => Health>0;
        public bool Targetable=>Alive&&!airborne&&!(Kind==EnemyKind.Boss&&game.PhasePending);
        bool airborne;
        int specialAttack;
        float specialTime,specialTotal;
        Vector2 specialFrom,specialTarget;
        bool dashHit;
        float trailAt;
        public void CancelPattern(){CancelElementalAttack();windup=leapTime=specialTime=0;airborne=false;specialAttack=0;attackTimer=.9f;if(warning!=null){Destroy(warning);warning=null;}}
        GuardianAscension ascension;
        float recoilTime;
        Vector2 recoilDirection;
        public void CinematicPose(float time,bool awakened,bool beckon){
            int pose=beckon?Mathf.Clamp(Mathf.FloorToInt(time*5)%4,0,3):0;
            Element form=awakened?game.StolenElement:Element.None;
            visual.sprite=EnemyArt.Guardian(false,0,pose,form);
            if(ascension!=null)ascension.SetForm(form);
            DungeonVisuals.Pose(visual,game.ActorRotation,.87f+Mathf.Sin(time*8)*.04f);
            visual.transform.localScale=Vector3.one*(2.65f*(1+.025f*Mathf.Sin(time*12)));
        }
        float leapTime,leapTotal,animationClock;
        Vector2 leapFrom,leapTarget;
        GameObject warning;
        SpriteRenderer warningFill,warningRing;
        float attackTimer, contactTimer, burnTime, slowTime, burnDps, flashTime;
        readonly BossAttackDirector attackDirector=new BossAttackDirector();
        IBossElementalAttack elementalAttack;
        float stagger;
        float windup,attackPose;
        Vector2 attackDirection;
        Vector2 push;
        public void Impact(Vector2 direction) {
            recoilTime=.12f;recoilDirection=direction;
            if(Kind==EnemyKind.Boss)return;
            stagger=Mathf.Max(stagger,s.hitStagger);
            push=direction*Mathf.Max(0,s.hitKnockback)*14f;
        }
        float pendingBurn, burnTextAt, statusVfxClock;
        public void Init(DungeonGame g,EnemyKind kind) {
            game=g;
            s=g.settings;
            Kind=kind;
            MaxHealth=kind==EnemyKind.Boss?s.bossHealth:kind==EnemyKind.Shooter?s.shooterHealth:s.meleeHealth;
            if(kind!=EnemyKind.Boss)MaxHealth*=1+Mathf.Max(0,g.Room-1)*Mathf.Max(0,s.roomHealthStep);
            MaxHealth*=g.EnemyHealthFactor;
            Health=MaxHealth;
            Color c=Color.white;
            float size=kind==EnemyKind.Boss?2.65f:.95f;
            visual=DungeonVisuals.Actor(transform,EnemyArt.Frame(kind,false,0),c,size,size*.43f,game.ActorRotation);
            if(kind==EnemyKind.Boss)ascension=GuardianAscension.Create(transform,visual.transform);
            attackTimer=Random.Range(.5f,1.1f);
        }
        public void Tick(float dt) {
            if(!Alive)return;
            DungeonVisuals.Pose(visual,game.ActorRotation,Kind==EnemyKind.Boss?.87f:.41f);
            float baseSize=Kind==EnemyKind.Boss?2.65f:.95f;
            visual.transform.localScale=new Vector3(baseSize,baseSize,1);
            if(Kind==EnemyKind.Boss)ascension.SetForm(game.StolenElement);
            recoilTime=Mathf.Max(0,recoilTime-dt);
            if(recoilTime>0){float k=Mathf.Sin(recoilTime/.12f*Mathf.PI);visual.transform.position+=(Vector3)(recoilDirection*k*(Kind==EnemyKind.Boss?.055f:.095f));float size=Kind==EnemyKind.Boss?2.65f:.95f;visual.transform.localScale=new Vector3(size*(1+.07f*k),size*(1-.07f*k),1);}
            if(burnTime>0) {
                float applied=Mathf.Min(dt,burnTime);
                burnTime-=applied;
                Hurt(burnDps*applied,false);
                if(!Alive||game.PhasePending)return;
            }
            if(pendingBurn>0 && (burnTime<=0 || Time.time>=burnTextAt))FlushBurn();
            slowTime=Mathf.Max(0,slowTime-dt);
            statusVfxClock-=dt;
            if(statusVfxClock<=0&&(burnTime>0||slowTime>0)) {
                statusVfxClock=.19f;
                ElementalVfx.Status(transform,Radius,burnTime>0?Element.Fire:Element.Ice);
            }
            flashTime=Mathf.Max(0,flashTime-dt);
            visual.color=flashTime>0?Color.Lerp(Color.white,new Color(1,.63f,.50f),Mathf.Clamp01(flashTime/.10f)*.65f):slowTime>0?new Color(.5f,.85f,1):burnTime>0?new Color(1,.65f,.35f):Color.white;
            if(Kind==EnemyKind.Boss&&elementalAttack!=null){
                visual.sprite=EnemyArt.Guardian(false,0,0,game.StolenElement);
                if(!elementalAttack.Tick(dt)){CancelElementalAttack();attackTimer=.55f*game.EnemyIntervalFactor;contactTimer=.5f;}
                return;
            }
            if(Kind==EnemyKind.Boss&&specialAttack!=0){TickSpecial(dt);return;}
            if(Kind==EnemyKind.Boss&&leapTime>0){TickLeap(dt);return;}
            Vector2 p=transform.position, delta=(Vector2)game.Player.transform.position-p;
            float dist=delta.magnitude;
            Vector2 dir=delta.normalized;
            float speed=Kind==EnemyKind.Boss?s.bossSpeed:Kind==EnemyKind.Shooter?s.shooterSpeed:s.meleeSpeed;
            speed*=game.EnemySpeedFactor;
            if(slowTime>0)speed*=1-s.iceSlow;
            float approach=Kind==EnemyKind.Melee? .65f : Kind==EnemyKind.Shooter?4.6f:3.2f;
            Vector2 motion=dist>approach?dir:Kind==EnemyKind.Shooter && dist<3.1f?-dir:Vector2.zero;
            motion+=game.Separation(this)*.75f;
            if(windup>0)motion=Vector2.zero;
            animationClock+=dt;
            bool moving=motion.sqrMagnitude>.04f;
            attackPose=Mathf.Max(0,attackPose-dt);
            if(Kind!=EnemyKind.Boss)visual.sprite=windup>0?EnemyArt.Attack(Kind,0):attackPose>0?EnemyArt.Attack(Kind,1):EnemyArt.Frame(Kind,moving,Mathf.FloorToInt(animationClock*(moving?8:3)));
            if(Kind==EnemyKind.Boss)visual.sprite=EnemyArt.Guardian(moving,Mathf.FloorToInt(animationClock*(moving?10:4)),windup>0?0:attackPose>0?Mathf.Clamp(Mathf.FloorToInt((.20f-attackPose)*20),0,3):-1,game.StolenElement);
            visual.transform.rotation=game.ActorRotation*Quaternion.Euler(0,0,windup>0?-8*(visual.flipX?-1:1):attackPose>0?8*(visual.flipX?-1:1):Mathf.Sin(animationClock*10)*2);
            float step=Mathf.Min(dt,stagger);
            stagger=Mathf.Max(0,stagger-dt);
            // Exponential decay integrates to approximately hitKnockback world units.
            float decay=Mathf.Exp(-14f*dt);
            transform.position=game.ClampPosition(p+Vector2.ClampMagnitude(motion,1)*speed*(dt-step)+push*(1-decay)/14f,Radius);
            push*=decay;
            if(Mathf.Abs((windup>0?attackDirection:dir).x)>.05f)visual.flipX=(windup>0?attackDirection:dir).x<0;
            contactTimer-=dt;attackTimer-=dt;
            if(windup>0) {
                windup-=dt;
                if(windup<=0) {
                    windup=0;attackPose=.20f;
                    Vector2 here=transform.position;
                    if(Kind==EnemyKind.Shooter) {
                        game.Fire(here,attackDirection,s.projectileSpeed*1.22f,s.projectileDamage,false);
                    } else if(Kind==EnemyKind.Melee) {
                        Vector2 target=(Vector2)game.Player.transform.position-here;
                        SlashEffect.Play(transform.parent,transform,attackDirection,1.0f,88,new Color(.83f,.77f,.57f),.20f,false);
                        if(target.magnitude<=Radius+.63f&&Vector2.Angle(attackDirection,target)<=65)game.Player.Hurt(s.meleeDamage);
                    } else BossAttack(here,attackDirection);
                }
                return;
            }
            if(Kind==EnemyKind.Boss&&dist<Radius+.45f&&contactTimer<=0) {
                game.BossHit(s.bossProjectileDamage);contactTimer=.8f;
            }
            if(attackTimer<=0&&(Kind!=EnemyKind.Melee||dist<Radius+.65f)) {
                attackDirection=dir.sqrMagnitude>.001f?dir:Vector2.right;
                windup=Kind==EnemyKind.Shooter?.40f:Kind==EnemyKind.Melee?.24f:.26f;
                float interval=Kind==EnemyKind.Shooter?s.shooterInterval:Kind==EnemyKind.Melee?.80f:s.bossInterval*(Health<MaxHealth*.4f?.7f:1);
                attackTimer=Mathf.Max(windup+.15f,interval*game.EnemyIntervalFactor);
                visual.sprite=Kind==EnemyKind.Boss?EnemyArt.Guardian(false,0,0,game.StolenElement):EnemyArt.Attack(Kind,0);
            }
        }
        public void RestoreForAwakening(float fraction) {
            if(Kind!=EnemyKind.Boss||!Alive)return;
            float before=Health;Health=Mathf.Min(MaxHealth,Health+MaxHealth*Mathf.Clamp01(fraction));
            if(Health>before)game.Feedback(transform.position,Health-before,FeedbackKind.Heal,1.2f);
        }
        public float Hurt(float damage,bool flash=true) {
            if(!Alive||(flash&&airborne)||(Kind==EnemyKind.Boss&&game.PhasePending))return 0;
            float applied=CombatRules.ClampDamage(Health,damage);
            if(Kind==EnemyKind.Boss)applied=game.LimitBossDamage(Health,MaxHealth,applied);
            Health-=applied;
            if(applied>0) {
                if(flash)game.Feedback(transform.position,applied,FeedbackKind.Damage,Radius+.25f);
                else {
                    if(pendingBurn<=0)burnTextAt=Time.time+.3f;
                    pendingBurn+=applied;
                }
            }
            if(flash)flashTime=.1f;
            if(!Alive) {
                CancelPattern();
                FlushBurn();
                game.RemoveEnemy(this);
                Destroy(gameObject);
            }
            return applied;
        }
        void FlushBurn() {
            if(pendingBurn<=0)return;
            game.Feedback(transform.position,pendingBurn,FeedbackKind.Burn,Radius+.25f);
            pendingBurn=0;
        }
        public void ApplyElement(Element e) {
            if(e==Element.Fire) {
                burnTime=s.fireDuration;
                burnDps=s.fireDps;
            }if(e==Element.Ice)slowTime=s.iceDuration;
        }
    }
}
